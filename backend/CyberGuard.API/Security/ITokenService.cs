using CyberGuard.API.Models;

namespace CyberGuard.API.Security
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
