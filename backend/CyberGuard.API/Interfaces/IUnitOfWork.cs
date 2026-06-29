namespace CyberGuard.API.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IAssetRepository Assets { get; }
        IScanRepository Scans { get; }
        IVulnerabilityRepository Vulnerabilities { get; }
        IScanJobRepository ScanJobs { get; }
        IScanResultRepository ScanResults { get; }
        IScanScheduleRepository ScanSchedules { get; }
        Task<int> CompleteAsync();
    }
}
