namespace CyberGuard.API.DTOs
{
    public class ScanDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string TargetHost { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string TriggeredByEmail { get; set; } = string.Empty;
    }
}
