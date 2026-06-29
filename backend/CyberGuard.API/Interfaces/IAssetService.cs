using CyberGuard.API.DTOs;

namespace CyberGuard.API.Interfaces
{
    public interface IAssetService
    {
        Task<IEnumerable<AssetDto>> GetAllAssetsAsync();
        Task<AssetDto?> GetAssetByIdAsync(int id);
        Task<AssetDto> CreateAssetAsync(CreateAssetDto dto);
        Task<AssetDto?> UpdateAssetAsync(int id, CreateAssetDto dto);
        Task<bool> DeleteAssetAsync(int id);
    }
}
