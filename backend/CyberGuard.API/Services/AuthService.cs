using CyberGuard.API.DTOs;
using CyberGuard.API.Interfaces;
using CyberGuard.API.Models;
using CyberGuard.API.Security;

namespace CyberGuard.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            _logger.LogInformation("Attempting to register user with email: {Email}", request.Email);

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                _logger.LogWarning("Registration failed: Email {Email} already exists.", request.Email);
                throw new ArgumentException("Email already exists.");
            }

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = passwordHash,
                Role = "User" // Default role
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("User registration successful for email: {Email}", request.Email);

            return new AuthResponse
            {
                Message = "Registration successful."
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            _logger.LogInformation("Attempting to log in user: {Email}", request.Email);

            var user = await _unitOfWork.Users.GetByEmailAsync(request.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User {Email} not found.", request.Email);
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                _logger.LogWarning("Login failed: Password mismatch for user {Email}.", request.Email);
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var token = _tokenService.GenerateToken(user);

            _logger.LogInformation("Login successful for user: {Email}", request.Email);

            return new AuthResponse
            {
                Message = "Login successful.",
                Token = token,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
