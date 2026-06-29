using System;

namespace CyberGuard.API.Models
{
    public class Scan
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public string TriggeredByEmail { get; set; } = string.Empty;

        // Navigation property
        public Asset? Asset { get; set; }
    }
}
