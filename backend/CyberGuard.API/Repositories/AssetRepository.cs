using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Repositories
{
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        public AssetRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Asset?> GetWithScansAsync(int id)
        {
            // If you want to include scans, use include
            return await Context.Assets
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}
