using IMS.API.DTOs;

namespace IMS.API.Interfaces
{
    public interface IAuthService
    {
        // Register a new user account
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);

        // Authenticate user and return JWT token
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);

        // Seed default admin account from configuration if no users exist
        Task SeedDefaultAdminAsync();
    }
}
