using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ScanJobsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ScanJobsController> _logger;

        public ScanJobsController(
            IUnitOfWork unitOfWork,
            IServiceScopeFactory scopeFactory,
            ILogger<ScanJobsController> logger)
        {
            _unitOfWork = unitOfWork;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetJobs()
        {
            var jobs = await _unitOfWork.ScanJobs.GetAllAsync();
            return Ok(jobs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetJob(int id)
        {
            var job = await _unitOfWork.ScanJobs.GetByIdAsync(id);
            if (job == null) return NotFound(new { message = $"ScanJob with ID {id} not found." });
            return Ok(job);
        }

        [HttpGet("{id}/results")]
        public async Task<IActionResult> GetJobResults(int id)
        {
            var results = await _unitOfWork.ScanResults.GetByJobIdAsync(id);
            return Ok(results);
        }

        [HttpPost("trigger")]
        public async Task<IActionResult> TriggerScan([FromBody] TriggerModuleScanDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var asset = await _unitOfWork.Assets.GetByIdAsync(dto.AssetId);
            if (asset == null) return NotFound(new { message = $"Asset with ID {dto.AssetId} not found." });

            var job = new ScanJob
            {
                AssetId = dto.AssetId,
                ScanType = dto.ScanType,
                Status = "Running",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ScanJobs.AddAsync(job);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Scheduled ScanJob {JobId} for ScanType {Type}. Launching background pipeline...", job.Id, job.ScanType);

            // Execute service calls in a new scope context to avoid DbContext disposal issues
            _ = Task.Run(async () =>
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var scopedUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    
                    try
                    {
                        switch (dto.ScanType)
                        {
                            case "PortScan":
                                var portScanner = scope.ServiceProvider.GetRequiredService<IPortScanner>();
                                await portScanner.ScanAsync(asset.TargetHost, job.Id);
                                break;
                            case "NetworkScan":
                                var networkScanner = scope.ServiceProvider.GetRequiredService<INetworkScanner>();
                                var targetSubnet = string.IsNullOrEmpty(dto.AdditionalConfig) ? "192.168.1.0/24" : dto.AdditionalConfig;
                                await networkScanner.ScanAsync(targetSubnet, job.Id);
                                break;
                            case "VulnerabilityScan":
                                var vulnerabilityScanner = scope.ServiceProvider.GetRequiredService<IVulnerabilityScanner>();
                                await vulnerabilityScanner.ScanAsync(asset.TargetHost, job.Id);
                                break;
                            case "MalwareScan":
                                var malwareScanner = scope.ServiceProvider.GetRequiredService<IMalwareScanner>();
                                var targetFilePath = string.IsNullOrEmpty(dto.AdditionalConfig) ? "/var/www/uploads/receipt.pdf" : dto.AdditionalConfig;
                                await malwareScanner.ScanFileAsync(targetFilePath, job.Id);
                                break;
                            case "PacketAnalysis":
                                var packetAnalyzer = scope.ServiceProvider.GetRequiredService<IPacketAnalyzer>();
                                var targetPcap = string.IsNullOrEmpty(dto.AdditionalConfig) ? "/var/log/traffic.pcap" : dto.AdditionalConfig;
                                await packetAnalyzer.AnalyzeAsync(targetPcap, job.Id);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Background module scan execution failed for Job {JobId}", job.Id);
                        
                        try
                        {
                            // Fetch fresh instance of job in the new scope context to avoid tracking issues
                            var scopedJob = await scopedUnitOfWork.ScanJobs.GetByIdAsync(job.Id);
                            if (scopedJob != null)
                            {
                                scopedJob.Status = "Failed";
                                scopedJob.CompletedAt = DateTime.UtcNow;
                                scopedJob.ResultsSummary = $"Execution failed: {ex.Message}";
                                scopedUnitOfWork.ScanJobs.Update(scopedJob);
                                await scopedUnitOfWork.CompleteAsync();
                            }
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogError(dbEx, "Failed to update failure state for Job {JobId}", job.Id);
                        }
                    }
                }
            });

            return AcceptedAtAction(nameof(GetJob), new { id = job.Id }, job);
        }

        [HttpPost("upload-pcap")]
        public async Task<IActionResult> UploadPcap(IFormFile file, [FromForm] int assetId)
        {
            if (file == null || file.Length == 0) return BadRequest(new { message = "PCAP file is required." });
            
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".pcap" && extension != ".pcapng")
            {
                return BadRequest(new { message = "Invalid file type. Only .pcap or .pcapng files are supported." });
            }

            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);
            if (asset == null) return NotFound(new { message = $"Asset with ID {assetId} not found." });

            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "pcap");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsDir, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var job = new ScanJob
            {
                AssetId = assetId,
                ScanType = "PacketAnalysis",
                Status = "Running",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ScanJobs.AddAsync(job);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("PCAP uploaded successfully. Launching background packet analysis Job {JobId} on file {File}...", job.Id, filePath);

            _ = Task.Run(async () =>
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var scopedUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    try
                    {
                        var packetAnalyzer = scope.ServiceProvider.GetRequiredService<IPacketAnalyzer>();
                        await packetAnalyzer.AnalyzeAsync(filePath, job.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Background PCAP analysis failed for Job {JobId}", job.Id);
                        try
                        {
                            var scopedJob = await scopedUnitOfWork.ScanJobs.GetByIdAsync(job.Id);
                            if (scopedJob != null)
                            {
                                scopedJob.Status = "Failed";
                                scopedJob.CompletedAt = DateTime.UtcNow;
                                scopedJob.ResultsSummary = $"PCAP analysis failed: {ex.Message}";
                                scopedUnitOfWork.ScanJobs.Update(scopedJob);
                                await scopedUnitOfWork.CompleteAsync();
                            }
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogError(dbEx, "Failed to update failure state for Job {JobId}", job.Id);
                        }
                    }
                }
            });

            return AcceptedAtAction(nameof(GetJob), new { id = job.Id }, job);
        }

        [HttpPost("upload-malware")]
        public async Task<IActionResult> UploadMalware(IFormFile file, [FromForm] int assetId)
        {
            if (file == null || file.Length == 0) return BadRequest(new { message = "File to scan is required." });

            var asset = await _unitOfWork.Assets.GetByIdAsync(assetId);
            if (asset == null) return NotFound(new { message = $"Asset with ID {assetId} not found." });

            var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "malware");
            if (!Directory.Exists(uploadsDir))
            {
                Directory.CreateDirectory(uploadsDir);
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsDir, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var job = new ScanJob
            {
                AssetId = assetId,
                ScanType = "MalwareScan",
                Status = "Running",
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.ScanJobs.AddAsync(job);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Malware test file uploaded. Launching background malware scan Job {JobId} on file {File}...", job.Id, filePath);

            _ = Task.Run(async () =>
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var scopedUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    try
                    {
                        var malwareScanner = scope.ServiceProvider.GetRequiredService<IMalwareScanner>();
                        await malwareScanner.ScanFileAsync(filePath, job.Id);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Background malware scan failed for Job {JobId}", job.Id);
                        try
                        {
                            var scopedJob = await scopedUnitOfWork.ScanJobs.GetByIdAsync(job.Id);
                            if (scopedJob != null)
                            {
                                scopedJob.Status = "Failed";
                                scopedJob.CompletedAt = DateTime.UtcNow;
                                scopedJob.ResultsSummary = $"Malware scan failed: {ex.Message}";
                                scopedUnitOfWork.ScanJobs.Update(scopedJob);
                                await scopedUnitOfWork.CompleteAsync();
                            }
                        }
                        catch (Exception dbEx)
                        {
                            _logger.LogError(dbEx, "Failed to update failure state for Job {JobId}", job.Id);
                        }
                    }
                }
            });

            return AcceptedAtAction(nameof(GetJob), new { id = job.Id }, job);
        }
    }
}
