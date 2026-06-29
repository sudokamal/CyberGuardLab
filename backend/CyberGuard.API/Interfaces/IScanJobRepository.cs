using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IScanJobRepository : IRepository<ScanJob>
    {
        Task<IEnumerable<ScanJob>> GetByAssetIdAsync(int assetId);
        Task<IEnumerable<ScanJob>> GetRecentJobsAsync(int count);
    }
}
