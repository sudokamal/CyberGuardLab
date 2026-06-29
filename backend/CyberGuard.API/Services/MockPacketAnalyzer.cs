using System;
using System.Text.Json;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;
using Microsoft.Extensions.Logging;

namespace CyberGuard.API.Services
{
    public class MockPacketAnalyzer : IPacketAnalyzer
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MockPacketAnalyzer> _logger;

        public MockPacketAnalyzer(IUnitOfWork unitOfWork, ILogger<MockPacketAnalyzer> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> AnalyzeAsync(string pcapFilePath, int scanJobId)
        {
            _logger.LogInformation("Simulating Mock PCAP statistics parsing on: {File} for ScanJob ID: {JobId}", pcapFilePath, scanJobId);

            await Task.Delay(500);

            var packetStats = new
            {
                TotalPacketsAnalyzed = 1500,
                ProtocolDistribution = new[]
                {
                    new { Protocol = "TCP", Count = 1200, Percentage = 80.0 },
                    new { Protocol = "UDP", Count = 200, Percentage = 13.3 },
                    new { Protocol = "DNS", Count = 100, Percentage = 6.7 }
                },
                SuspiciousEventsCount = 0
            };

            var detailsJson = JsonSerializer.Serialize(packetStats);

            var scanResult = new ScanResult
            {
                ScanJobId = scanJobId,
                Title = "PCAP File Distribution",
                Severity = "Info",
                DetailsJson = detailsJson,
                DetectedAt = DateTime.UtcNow
            };

            await _unitOfWork.ScanResults.AddAsync(scanResult);

            var job = await _unitOfWork.ScanJobs.GetByIdAsync(scanJobId);
            if (job != null)
            {
                job.Status = "Completed";
                job.CompletedAt = DateTime.UtcNow;
                job.ResultsSummary = "Analyzed 1500 packets. Distribution: 80% TCP, 13% UDP, 7% DNS.";
                _unitOfWork.ScanJobs.Update(job);
            }

            await _unitOfWork.CompleteAsync();
            return job?.ResultsSummary ?? "Completed";
        }
    }
}
