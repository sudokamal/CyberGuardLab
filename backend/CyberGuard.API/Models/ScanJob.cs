using System;

namespace CyberGuard.API.Models
{
    public class ScanJob
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string ScanType { get; set; } = "PortScan"; // PortScan, NetworkScan, VulnerabilityScan, MalwareScan, PacketAnalysis
        public string Status { get; set; } = "Pending"; // Pending, Running, Completed, Failed
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }
        public string ResultsSummary { get; set; } = string.Empty;

        // Navigation properties
        public Asset? Asset { get; set; }
    }
}
