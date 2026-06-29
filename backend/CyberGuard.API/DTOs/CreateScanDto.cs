using System.ComponentModel.DataAnnotations;

namespace CyberGuard.API.DTOs
{
    public class CreateScanDto
    {
        [Required(ErrorMessage = "AssetId is required.")]
        public int AssetId { get; set; }
    }
}
