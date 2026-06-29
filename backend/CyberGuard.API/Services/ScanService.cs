using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CyberGuard.API.Services
{
    public class ScanService : IScanService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ScanService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;

        public ScanService(
            IUnitOfWork unitOfWork, 
            ILogger<ScanService> logger,
            IConfiguration configuration,
            IServiceScopeFactory scopeFactory)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _configuration = configuration;
            _scopeFactory = scopeFactory;
        }

        public async Task<IEnumerable<ScanDto>> GetAllScansAsync()
        {
            _logger.LogInformation("Retrieving all scans.");
            var scans = await _unitOfWork.Scans.GetAllWithAssetsAsync();
            return scans.Select(s => new ScanDto
            {
                Id = s.Id,
                AssetId = s.AssetId,
                TargetHost = s.Asset?.TargetHost ?? string.Empty,
                Label = s.Asset?.Label ?? string.Empty,
                Status = s.Status,
                StartedAt = s.StartedAt,
                CompletedAt = s.CompletedAt,
                TriggeredByEmail = s.TriggeredByEmail
            });
        }

        public async Task<ScanDto?> GetScanByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving scan by ID: {Id}", id);
            var scan = await _unitOfWork.Scans.GetWithVulnerabilitiesAsync(id);
            if (scan == null) return null;

            return new ScanDto
            {
                Id = scan.Id,
                AssetId = scan.AssetId,
                TargetHost = scan.Asset?.TargetHost ?? string.Empty,
                Label = scan.Asset?.Label ?? string.Empty,
                Status = scan.Status,
                StartedAt = scan.StartedAt,
                CompletedAt = scan.CompletedAt,
                TriggeredByEmail = scan.TriggeredByEmail
            };
        }

        public async Task<ScanDto> TriggerScanAsync(CreateScanDto dto, string userEmail)
        {
            _logger.LogInformation("Triggering new scan for AssetId: {AssetId} by user: {Email}", dto.AssetId, userEmail);

            var asset = await _unitOfWork.Assets.GetByIdAsync(dto.AssetId);
            if (asset == null)
            {
                _logger.LogWarning("Failed to trigger scan: Asset with ID {AssetId} not found.", dto.AssetId);
                throw new KeyNotFoundException($"Asset with ID {dto.AssetId} not found.");
            }

            var scan = new Scan
            {
                AssetId = dto.AssetId,
                Status = "Running",
                StartedAt = DateTime.UtcNow,
                TriggeredByEmail = userEmail
            };

            await _unitOfWork.Scans.AddAsync(scan);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Scan successfully created with ID: {ScanId}. Starting background process...", scan.Id);

            var scriptPath = _configuration["Scanner:ScriptPath"];
            var callbackUrl = _configuration["Scanner:CallbackUrl"];

            // Start scanner process asynchronously
            _ = Task.Run(async () =>
            {
                try
                {
                    using var process = new System.Diagnostics.Process();
                    process.StartInfo.FileName = "python3";
                    process.StartInfo.Arguments = $"\"{scriptPath}\" \"{asset.TargetHost}\" {scan.Id} \"{callbackUrl}\"";
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.CreateNoWindow = true;

                    _logger.LogInformation("Starting scanner process for Scan ID {ScanId}: python3 {Args}", scan.Id, process.StartInfo.Arguments);

                    process.Start();

                    // Read output logs
                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    await process.WaitForExitAsync();

                    _logger.LogInformation("Scanner process for Scan ID {ScanId} finished. Exit code: {ExitCode}", scan.Id, process.ExitCode);

                    if (process.ExitCode != 0)
                    {
                        _logger.LogError("Scanner process error for Scan ID {ScanId}. Error: {Error}. Output: {Output}", scan.Id, error, output);
                        
                        using var scope = _scopeFactory.CreateScope();
                        var dbUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                        var dbScan = await dbUnitOfWork.Scans.GetByIdAsync(scan.Id);
                        if (dbScan != null && dbScan.Status == "Running")
                        {
                            dbScan.Status = "Failed";
                            dbScan.CompletedAt = DateTime.UtcNow;
                            dbUnitOfWork.Scans.Update(dbScan);
                            await dbUnitOfWork.CompleteAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception occurred while executing scanner process for Scan ID {ScanId}", scan.Id);
                    
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var dbUnitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                        var dbScan = await dbUnitOfWork.Scans.GetByIdAsync(scan.Id);
                        if (dbScan != null)
                        {
                            dbScan.Status = "Failed";
                            dbScan.CompletedAt = DateTime.UtcNow;
                            dbUnitOfWork.Scans.Update(dbScan);
                            await dbUnitOfWork.CompleteAsync();
                        }
                    }
                    catch (Exception dbEx)
                    {
                        _logger.LogError(dbEx, "Failed to update scan status to Failed in database for Scan ID {ScanId}", scan.Id);
                    }
                }
            });

            return new ScanDto
            {
                Id = scan.Id,
                AssetId = scan.AssetId,
                TargetHost = asset.TargetHost,
                Label = asset.Label,
                Status = scan.Status,
                StartedAt = scan.StartedAt,
                TriggeredByEmail = scan.TriggeredByEmail
            };
        }

        public async Task<bool> SubmitScanResultAsync(ScanResultDto resultDto)
        {
            _logger.LogInformation("Submitting scan results for ScanId: {ScanId}", resultDto.ScanId);

            var scan = await _unitOfWork.Scans.GetByIdAsync(resultDto.ScanId);
            if (scan == null)
            {
                _logger.LogWarning("Failed to submit scan results: Scan with ID {ScanId} not found.", resultDto.ScanId);
                return false;
            }

            scan.Status = resultDto.Status;
            scan.CompletedAt = DateTime.UtcNow;

            _unitOfWork.Scans.Update(scan);

            // Remove existing findings to avoid duplicate submissions
            var existingFindings = await _unitOfWork.Vulnerabilities.GetByScanIdAsync(resultDto.ScanId);
            foreach (var item in existingFindings)
            {
                _unitOfWork.Vulnerabilities.Remove(item);
            }

            // Add new findings
            if (resultDto.Findings != null && resultDto.Findings.Any())
            {
                foreach (var finding in resultDto.Findings)
                {
                    var vulnerability = new Vulnerability
                    {
                        ScanId = resultDto.ScanId,
                        Title = finding.Title,
                        Severity = finding.Severity,
                        Port = finding.Port,
                        Protocol = finding.Protocol,
                        Description = finding.Description,
                        Remediation = finding.Remediation
                    };
                    await _unitOfWork.Vulnerabilities.AddAsync(vulnerability);
                }
            }

            await _unitOfWork.CompleteAsync();
            _logger.LogInformation("Successfully saved {FindingCount} findings and updated scan status to: {Status}", resultDto.Findings?.Count ?? 0, resultDto.Status);
            return true;
        }

        public async Task<IEnumerable<VulnerabilityDto>> GetVulnerabilitiesByScanIdAsync(int scanId)
        {
            _logger.LogInformation("Retrieving vulnerabilities for ScanId: {ScanId}", scanId);

            var vulnerabilities = await _unitOfWork.Vulnerabilities.GetByScanIdAsync(scanId);
            return vulnerabilities.Select(v => new VulnerabilityDto
            {
                Id = v.Id,
                ScanId = v.ScanId,
                Title = v.Title,
                Severity = v.Severity,
                Port = v.Port,
                Protocol = v.Protocol,
                Description = v.Description,
                Remediation = v.Remediation
            });
        }
    }
}
