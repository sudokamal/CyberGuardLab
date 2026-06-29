using System;

namespace CyberGuard.API.Models
{
    public class ScanResult
    {
        public int Id { get; set; }
        public int ScanJobId { get; set; }
        public string Severity { get; set; } = "Info"; // Info, Low, Medium, High, Critical
        public string Title { get; set; } = string.Empty;
        public string DetailsJson { get; set; } = "{}"; // JSON payload storing domain-specific findings securely
        public DateTime DetectedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ScanJob? ScanJob { get; set; }
    }
}
