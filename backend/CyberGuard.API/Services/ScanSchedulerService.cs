using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Services
{
    public class ScanSchedulerService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ScanSchedulerService> _logger;

        public ScanSchedulerService(IServiceScopeFactory scopeFactory, ILogger<ScanSchedulerService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Scan Scheduler Service starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndTriggerScheduledScansAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in Scan Scheduler Service loop.");
                }

                // Check every 30 seconds
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }

            _logger.LogInformation("Scan Scheduler Service stopping.");
        }

        private async Task CheckAndTriggerScheduledScansAsync()
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var now = DateTime.UtcNow;

                // Find active schedules that are due
                var schedules = await unitOfWork.ScanSchedules.FindAsync(s => s.IsActive && s.ScheduledTime <= now);

                foreach (var schedule in schedules)
                {
                    _logger.LogInformation("Triggering scheduled scan ID {ScheduleId} (Type: {Type}) for Asset ID {AssetId}", 
                        schedule.Id, schedule.ScanType, schedule.AssetId);

                    // 1. Create the ScanJob
                    var job = new ScanJob
                    {
                        AssetId = schedule.AssetId,
                        ScanType = schedule.ScanType,
                        Status = "Running",
                        CreatedAt = now
                    };

                    await unitOfWork.ScanJobs.AddAsync(job);

                    // 2. Update Schedule Run Times
                    schedule.LastRunTime = now;
                    if (schedule.ScheduleType == "Once")
                    {
                        schedule.IsActive = false;
                    }
                    else
                    {
                        schedule.ScheduledTime = now.AddMinutes(schedule.IntervalMinutes);
                    }

                    unitOfWork.ScanSchedules.Update(schedule);
                    await unitOfWork.CompleteAsync();

                    // Extract parameters locally to avoid referencing tracked entity from disposed outer context inside background task
                    int targetAssetId = schedule.AssetId;
                    string targetScanType = schedule.ScanType;
                    string targetConfig = schedule.AdditionalConfig;
                    int targetJobId = job.Id;

                    // 3. Trigger scanner background task
                    _ = Task.Run(async () =>
                    {
                        using (var scanScope = _scopeFactory.CreateScope())
                        {
                            var scopedUnitOfWork = scanScope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                            var asset = await scopedUnitOfWork.Assets.GetByIdAsync(targetAssetId);
                            if (asset == null)
                            {
                                _logger.LogError("Asset ID {AssetId} not found for scheduled job {JobId}", targetAssetId, targetJobId);
                                return;
                            }

                            try
                            {
                                switch (targetScanType)
                                {
                                    case "PortScan":
                                        var portScanner = scanScope.ServiceProvider.GetRequiredService<IPortScanner>();
                                        await portScanner.ScanAsync(asset.TargetHost, targetJobId);
                                        break;
                                    case "NetworkScan":
                                        var networkScanner = scanScope.ServiceProvider.GetRequiredService<INetworkScanner>();
                                        var targetSubnet = string.IsNullOrEmpty(targetConfig) ? "192.168.1.0/24" : targetConfig;
                                        await networkScanner.ScanAsync(targetSubnet, targetJobId);
                                        break;
                                    case "VulnerabilityScan":
                                        var vulnerabilityScanner = scanScope.ServiceProvider.GetRequiredService<IVulnerabilityScanner>();
                                        await vulnerabilityScanner.ScanAsync(asset.TargetHost, targetJobId);
                                        break;
                                    case "MalwareScan":
                                        var malwareScanner = scanScope.ServiceProvider.GetRequiredService<IMalwareScanner>();
                                        var targetFilePath = string.IsNullOrEmpty(targetConfig) ? "/var/www/uploads/receipt.pdf" : targetConfig;
                                        await malwareScanner.ScanFileAsync(targetFilePath, targetJobId);
                                        break;
                                    case "PacketAnalysis":
                                        var packetAnalyzer = scanScope.ServiceProvider.GetRequiredService<IPacketAnalyzer>();
                                        var targetPcap = string.IsNullOrEmpty(targetConfig) ? "/var/log/traffic.pcap" : targetConfig;
                                        await packetAnalyzer.AnalyzeAsync(targetPcap, targetJobId);
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "Background scheduled module scan execution failed for Job {JobId}", targetJobId);
                                try
                                {
                                    var scopedJob = await scopedUnitOfWork.ScanJobs.GetByIdAsync(targetJobId);
                                    if (scopedJob != null)
                                    {
                                        scopedJob.Status = "Failed";
                                        scopedJob.CompletedAt = DateTime.UtcNow;
                                        scopedJob.ResultsSummary = $"Scheduled run failed: {ex.Message}";
                                        scopedUnitOfWork.ScanJobs.Update(scopedJob);
                                        await scopedUnitOfWork.CompleteAsync();
                                    }
                                }
                                catch (Exception dbEx)
                                {
                                    _logger.LogError(dbEx, "Failed to update failure state for Job {JobId}", targetJobId);
                                }
                            }
                        }
                    });
                }
            }
        }
    }
}
