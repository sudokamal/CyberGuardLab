using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Repositories
{
    public class ScanRepository : Repository<Scan>, IScanRepository
    {
        public ScanRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Scan>> GetByAssetIdAsync(int assetId)
        {
            return await Context.Scans
                .Where(s => s.AssetId == assetId)
                .ToListAsync();
        }

        public async Task<Scan?> GetWithVulnerabilitiesAsync(int id)
        {
            return await Context.Scans
                .Include(s => s.Asset)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Scan>> GetAllWithAssetsAsync()
        {
            return await Context.Scans
                .Include(s => s.Asset)
                .ToListAsync();
        }
    }
}
