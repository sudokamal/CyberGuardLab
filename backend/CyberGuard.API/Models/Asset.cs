using System;

namespace CyberGuard.API.Models
{
    public class Asset
    {
        public int Id { get; set; }
        public string TargetHost { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
