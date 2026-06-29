using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Services
{
    public class AssetService : IAssetService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AssetService> _logger;

        public AssetService(IUnitOfWork unitOfWork, ILogger<AssetService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IEnumerable<AssetDto>> GetAllAssetsAsync()
        {
            _logger.LogInformation("Retrieving all assets.");
            var assets = await _unitOfWork.Assets.GetAllAsync();
            return assets.Select(a => new AssetDto
            {
                Id = a.Id,
                TargetHost = a.TargetHost,
                Label = a.Label,
                CreatedAt = a.CreatedAt
            });
        }

        public async Task<AssetDto?> GetAssetByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving asset with ID: {Id}", id);
            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null) return null;

            return new AssetDto
            {
                Id = asset.Id,
                TargetHost = asset.TargetHost,
                Label = asset.Label,
                CreatedAt = asset.CreatedAt
            };
        }

        public async Task<AssetDto> CreateAssetAsync(CreateAssetDto dto)
        {
            _logger.LogInformation("Creating asset with TargetHost: {TargetHost}", dto.TargetHost);

            var asset = new Asset
            {
                TargetHost = dto.TargetHost,
                Label = dto.Label,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Assets.AddAsync(asset);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Asset created successfully with ID: {Id}", asset.Id);

            return new AssetDto
            {
                Id = asset.Id,
                TargetHost = asset.TargetHost,
                Label = asset.Label,
                CreatedAt = asset.CreatedAt
            };
        }

        public async Task<AssetDto?> UpdateAssetAsync(int id, CreateAssetDto dto)
        {
            _logger.LogInformation("Updating asset with ID: {Id}", id);

            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null)
            {
                _logger.LogWarning("Asset update failed: Asset with ID {Id} not found.", id);
                return null;
            }

            asset.TargetHost = dto.TargetHost;
            asset.Label = dto.Label;

            _unitOfWork.Assets.Update(asset);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Asset updated successfully with ID: {Id}", asset.Id);

            return new AssetDto
            {
                Id = asset.Id,
                TargetHost = asset.TargetHost,
                Label = asset.Label,
                CreatedAt = asset.CreatedAt
            };
        }

        public async Task<bool> DeleteAssetAsync(int id)
        {
            _logger.LogInformation("Deleting asset with ID: {Id}", id);

            var asset = await _unitOfWork.Assets.GetByIdAsync(id);
            if (asset == null)
            {
                _logger.LogWarning("Asset deletion failed: Asset with ID {Id} not found.", id);
                return false;
            }

            _unitOfWork.Assets.Remove(asset);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Asset deleted successfully with ID: {Id}", id);
            return true;
        }
    }
}
