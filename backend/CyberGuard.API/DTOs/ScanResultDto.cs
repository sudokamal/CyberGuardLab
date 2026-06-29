using System.Collections.Generic;

namespace CyberGuard.API.DTOs
{
    public class ScanResultDto
    {
        public int ScanId { get; set; }
        public string Status { get; set; } = "Completed";
        public List<FindingDto> Findings { get; set; } = new();
    }

    public class FindingDto
    {
        public string Title { get; set; } = string.Empty;
        public string Severity { get; set; } = "Info";
        public int Port { get; set; }
        public string Protocol { get; set; } = "TCP";
        public string Description { get; set; } = string.Empty;
        public string Remediation { get; set; } = string.Empty;
    }
}
