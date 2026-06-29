using Microsoft.EntityFrameworkCore;
using CyberGuard.API.Models;

namespace CyberGuard.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<Scan> Scans { get; set; }
        public DbSet<Vulnerability> Vulnerabilities { get; set; }
        public DbSet<ScanJob> ScanJobs { get; set; }
        public DbSet<ScanResult> ScanResults { get; set; }
        public DbSet<ScanSchedule> ScanSchedules { get; set; }
    }
}