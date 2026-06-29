using System.ComponentModel.DataAnnotations;

namespace CyberGuard.API.DTOs
{
    public class CreateAssetDto
    {
        [Required(ErrorMessage = "Target host is required.")]
        [StringLength(255, ErrorMessage = "Target host cannot exceed 255 characters.")]
        public string TargetHost { get; set; } = string.Empty;

        [Required(ErrorMessage = "Label is required.")]
        [StringLength(100, ErrorMessage = "Label cannot exceed 100 characters.")]
        public string Label { get; set; } = string.Empty;
    }
}
