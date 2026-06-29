using CyberGuard.API.DTOs;

namespace CyberGuard.API.Interfaces
{
    public interface IScanService
    {
        Task<IEnumerable<ScanDto>> GetAllScansAsync();
        Task<ScanDto?> GetScanByIdAsync(int id);
        Task<ScanDto> TriggerScanAsync(CreateScanDto dto, string userEmail);
        Task<bool> SubmitScanResultAsync(ScanResultDto resultDto);
        Task<IEnumerable<VulnerabilityDto>> GetVulnerabilitiesByScanIdAsync(int scanId);
    }
}
