using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Repositories
{
    public class ScanJobRepository : Repository<ScanJob>, IScanJobRepository
    {
        public ScanJobRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ScanJob>> GetByAssetIdAsync(int assetId)
        {
            return await Context.ScanJobs
                .Where(j => j.AssetId == assetId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ScanJob>> GetRecentJobsAsync(int count)
        {
            return await Context.ScanJobs
                .Include(j => j.Asset)
                .OrderByDescending(j => j.CreatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
