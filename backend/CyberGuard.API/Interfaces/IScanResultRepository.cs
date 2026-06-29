using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IScanResultRepository : IRepository<ScanResult>
    {
        Task<IEnumerable<ScanResult>> GetByJobIdAsync(int jobId);
        Task<IEnumerable<ScanResult>> GetBySeverityAsync(string severity);
        Task<int> GetCountBySeverityAsync(string severity);
    }
}
