using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;

namespace CyberGuard.API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IUserRepository Users { get; }
        public IAssetRepository Assets { get; }
        public IScanRepository Scans { get; }
        public IVulnerabilityRepository Vulnerabilities { get; }
        public IScanJobRepository ScanJobs { get; }
        public IScanResultRepository ScanResults { get; }
        public IScanScheduleRepository ScanSchedules { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Assets = new AssetRepository(_context);
            Scans = new ScanRepository(_context);
            Vulnerabilities = new VulnerabilityRepository(_context);
            ScanJobs = new ScanJobRepository(_context);
            ScanResults = new ScanResultRepository(_context);
            ScanSchedules = new ScanScheduleRepository(_context);
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
