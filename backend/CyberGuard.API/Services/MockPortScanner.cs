using System;
using System.Text.Json;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;
using Microsoft.Extensions.Logging;

namespace CyberGuard.API.Services
{
    public class MockPortScanner : IPortScanner
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<MockPortScanner> _logger;

        public MockPortScanner(IUnitOfWork unitOfWork, ILogger<MockPortScanner> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> ScanAsync(string host, int scanJobId)
        {
            _logger.LogInformation("Simulating Mock Port Scan on target: {Host} for ScanJob ID: {JobId}", host, scanJobId);

            // Simulate slight delay
            await Task.Delay(500);

            var findings = new[]
            {
                new { Port = 22, Service = "SSH", State = "Open", Version = "OpenSSH 8.9p1" },
                new { Port = 80, Service = "HTTP", State = "Open", Version = "nginx 1.21.6" },
                new { Port = 443, Service = "HTTPS", State = "Open", Version = "nginx 1.21.6" }
            };

            var detailsJson = JsonSerializer.Serialize(findings);

            var scanResult = new ScanResult
            {
                ScanJobId = scanJobId,
                Title = "Open Ports Analysis",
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
                job.ResultsSummary = "Found 3 open ports (22, 80, 443).";
                _unitOfWork.ScanJobs.Update(job);
            }

            await _unitOfWork.CompleteAsync();
            return job?.ResultsSummary ?? "Completed";
        }
    }
}
