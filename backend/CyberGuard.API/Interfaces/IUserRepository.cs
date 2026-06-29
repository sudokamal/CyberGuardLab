using CyberGuard.API.Models;

namespace CyberGuard.API.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
