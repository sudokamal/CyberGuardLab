using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IScanScheduleRepository : IRepository<ScanSchedule>
    {
        Task<IEnumerable<ScanSchedule>> GetActiveSchedulesAsync();
        Task<IEnumerable<ScanSchedule>> GetByAssetIdAsync(int assetId);
    }
}
