namespace CyberGuard.API.DTOs
{
    public class AssetDto
    {
        public int Id { get; set; }
        public string TargetHost { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
