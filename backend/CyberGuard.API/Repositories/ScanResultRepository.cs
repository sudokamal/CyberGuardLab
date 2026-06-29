using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Data;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;

namespace CyberGuard.API.Repositories
{
    public class ScanResultRepository : Repository<ScanResult>, IScanResultRepository
    {
        public ScanResultRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ScanResult>> GetByJobIdAsync(int jobId)
        {
            return await Context.ScanResults
                .Where(r => r.ScanJobId == jobId)
                .OrderByDescending(r => r.DetectedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ScanResult>> GetBySeverityAsync(string severity)
        {
            return await Context.ScanResults
                .Where(r => r.Severity.ToLower() == severity.ToLower())
                .ToListAsync();
        }

        public async Task<int> GetCountBySeverityAsync(string severity)
        {
            return await Context.ScanResults
                .CountAsync(r => r.Severity.ToLower() == severity.ToLower());
        }
    }
}
