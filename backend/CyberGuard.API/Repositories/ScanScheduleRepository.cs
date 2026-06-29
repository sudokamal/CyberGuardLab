using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Repositories
{
    public class ScanScheduleRepository : Repository<ScanSchedule>, IScanScheduleRepository
    {
        public ScanScheduleRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ScanSchedule>> GetActiveSchedulesAsync()
        {
            return await Context.ScanSchedules
                .Include(s => s.Asset)
                .Where(s => s.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ScanSchedule>> GetByAssetIdAsync(int assetId)
        {
            return await Context.ScanSchedules
                .Include(s => s.Asset)
                .Where(s => s.AssetId == assetId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }
    }
}
