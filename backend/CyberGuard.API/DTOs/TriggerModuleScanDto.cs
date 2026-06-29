using System.ComponentModel.DataAnnotations;

namespace CyberGuard.API.DTOs
{
    public class TriggerModuleScanDto
    {
        [Required(ErrorMessage = "AssetId is required.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "ScanType is required.")]
        [RegularExpression("^(PortScan|NetworkScan|VulnerabilityScan|MalwareScan|PacketAnalysis)$", 
            ErrorMessage = "ScanType must be one of: PortScan, NetworkScan, VulnerabilityScan, MalwareScan, PacketAnalysis")]
        public string ScanType { get; set; } = "PortScan";

        // Subnet specification (for NetworkScan) or relative file path (for MalwareScan / PacketAnalysis)
        public string AdditionalConfig { get; set; } = string.Empty;
    }
}
