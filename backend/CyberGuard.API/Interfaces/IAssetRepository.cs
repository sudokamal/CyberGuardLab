using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IAssetRepository : IRepository<Asset>
    {
        Task<Asset?> GetWithScansAsync(int id);
    }
}
