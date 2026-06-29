using System;

namespace CyberGuard.API.Models
{
    public class ScanSchedule
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string ScanType { get; set; } = "PortScan"; // PortScan, NetworkScan, VulnerabilityScan, MalwareScan, PacketAnalysis
        public string ScheduleType { get; set; } = "Daily"; // Once, Daily, Weekly
        public DateTime ScheduledTime { get; set; } = DateTime.UtcNow;
        public int IntervalMinutes { get; set; } = 1440; // Default Daily
        public bool IsActive { get; set; } = true;
        public DateTime? LastRunTime { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string AdditionalConfig { get; set; } = string.Empty;

        // Navigation properties
        public Asset? Asset { get; set; }
    }
}
