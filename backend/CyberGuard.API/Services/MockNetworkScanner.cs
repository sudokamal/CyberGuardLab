using System;
using System.Text.Json;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;
using Microsoft.Extensions.Logging;

namespace CyberGuard.API.Services
{
    public class MockNetworkScanner : INetworkScanner
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MockNetworkScanner> _logger;

        public MockNetworkScanner(IUnitOfWork unitOfWork, ILogger<MockNetworkScanner> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> ScanAsync(string subnet, int scanJobId)
        {
            _logger.LogInformation("Simulating Mock Network discovery on: {Subnet} for ScanJob ID: {JobId}", subnet, scanJobId);

            await Task.Delay(500);

            var discoveredHosts = new[]
            {
                new { IPAddress = "192.168.1.1", Hostname = "router.local", MacAddress = "AA:BB:CC:DD:EE:01", Status = "Active" },
                new { IPAddress = "192.168.1.50", Hostname = "workstation-01.local", MacAddress = "AA:BB:CC:DD:EE:15", Status = "Active" },
                new { IPAddress = "192.168.1.100", Hostname = "server-01.local", MacAddress = "AA:BB:CC:DD:EE:99", Status = "Active" }
            };

            var detailsJson = JsonSerializer.Serialize(discoveredHosts);

            var scanResult = new ScanResult
            {
                ScanJobId = scanJobId,
                Title = "Network Hosts Discovery",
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
                job.ResultsSummary = "Discovered 3 active hosts within subnet.";
                _unitOfWork.ScanJobs.Update(job);
            }

            await _unitOfWork.CompleteAsync();
            return job?.ResultsSummary ?? "Completed";
        }
    }
}
