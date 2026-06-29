using System;
using System.ComponentModel.DataAnnotations;

namespace CyberGuard.API.DTOs
{
    public class CreateScanScheduleDto
    {
        [Required]
        public int AssetId { get; set; }

        [Required]
        public string ScanType { get; set; } = "PortScan"; // PortScan, NetworkScan, VulnerabilityScan, MalwareScan, PacketAnalysis

        [Required]
        public string ScheduleType { get; set; } = "Daily"; // Once, Daily, Weekly

        [Required]
        public DateTime ScheduledTime { get; set; }

        public int IntervalMinutes { get; set; } = 1440; // Default Daily

        public string AdditionalConfig { get; set; } = string.Empty;
    }

    public class ScanScheduleDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string TargetHost { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string ScanType { get; set; } = "PortScan";
        public string ScheduleType { get; set; } = "Daily";
        public DateTime ScheduledTime { get; set; }
        public int IntervalMinutes { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastRunTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AdditionalConfig { get; set; } = string.Empty;
    }
}
