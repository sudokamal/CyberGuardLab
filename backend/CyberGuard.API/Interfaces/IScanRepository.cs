using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IScanRepository : IRepository<Scan>
    {
        Task<IEnumerable<Scan>> GetByAssetIdAsync(int assetId);
        Task<Scan?> GetWithVulnerabilitiesAsync(int id);
        Task<IEnumerable<Scan>> GetAllWithAssetsAsync();
    }
}
