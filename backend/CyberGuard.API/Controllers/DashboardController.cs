using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CyberGuard.API.Interfaces;

namespace CyberGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var assets = await _unitOfWork.Assets.GetAllAsync();
            var scans = await _unitOfWork.Scans.GetAllAsync();
            var scanJobs = await _unitOfWork.ScanJobs.GetAllAsync();

            var criticalCount = await _unitOfWork.ScanResults.GetCountBySeverityAsync("Critical");
            var highCount = await _unitOfWork.ScanResults.GetCountBySeverityAsync("High");
            var mediumCount = await _unitOfWork.ScanResults.GetCountBySeverityAsync("Medium");
            var lowCount = await _unitOfWork.ScanResults.GetCountBySeverityAsync("Low");
            var infoCount = await _unitOfWork.ScanResults.GetCountBySeverityAsync("Info");

            // Also include counts from legacy Vulnerabilities table
            var legacyVulnerabilities = await _unitOfWork.Vulnerabilities.GetAllAsync();
            foreach (var vuln in legacyVulnerabilities)
            {
                switch (vuln.Severity.ToLower())
                {
                    case "critical":
                        criticalCount++;
                        break;
                    case "high":
                        highCount++;
                        break;
                    case "medium":
                        mediumCount++;
                        break;
                    case "low":
                        lowCount++;
                        break;
                    default:
                        infoCount++;
                        break;
                }
            }

            var recentJobs = await _unitOfWork.ScanJobs.GetRecentJobsAsync(5);

            var summary = new
            {
                TotalAssets = assets.Count(),
                TotalScansCount = scans.Count() + scanJobs.Count(),
                VulnerabilitySeverityStats = new
                {
                    Critical = criticalCount,
                    High = highCount,
                    Medium = mediumCount,
                    Low = lowCount,
                    Info = infoCount
                },
                RecentJobs = recentJobs.Select(j => new
                {
                    j.Id,
                    j.ScanType,
                    j.Status,
                    j.CreatedAt,
                    j.CompletedAt,
                    j.ResultsSummary,
                    TargetHost = j.Asset?.TargetHost ?? "Unknown",
                    Label = j.Asset?.Label ?? "Unknown"
                })
            };

            return Ok(summary);
        }
    }
}
