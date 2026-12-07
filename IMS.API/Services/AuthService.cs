using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IMS.API.DTOs;
using IMS.API.Interfaces;
using IMS.Data.Context;
using IMS.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace IMS.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Register a new user
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            string username = dto.Username.Trim();

            bool exists = await _context.Users
                .AnyAsync(u => u.Username.ToLower() == username.ToLower());

            if (exists)
            {
                return null;
            }

            // First user becomes Admin if none exist; all subsequent public registrations are Employee.
            bool hasAnyUsers = await _context.Users.AnyAsync();

            var user = new User
            {
                Username = username,
                FullName = dto.FullName.Trim(),
                Role = hasAnyUsers ? "Employee" : "Admin",
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return GenerateAuthResponse(user);
        }

        // Login an existing user
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            string username = dto.Username.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.IsActive && u.Username.ToLower() == username.ToLower());

            if (user == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return GenerateAuthResponse(user);
        }

        // Seed default admin account if configured and Users table is empty
        public async Task SeedDefaultAdminAsync()
        {
            if (await _context.Users.AnyAsync())
            {
                return;
            }

            string? adminUsername = _configuration["SeedAdmin:Username"];
            string? adminPassword = _configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(adminUsername) || string.IsNullOrWhiteSpace(adminPassword))
            {
                return;
            }

            var admin = new User
            {
                Username = adminUsername.Trim(),
                FullName = _configuration["SeedAdmin:FullName"] ?? "System Administrator",
                Role = "Admin",
                IsActive = true
            };

            admin.PasswordHash = _passwordHasher.HashPassword(admin, adminPassword);

            _context.Users.Add(admin);
            await _context.SaveChangesAsync();
        }

        private AuthResponseDto GenerateAuthResponse(User user)
        {
            string key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key is not configured.");
            string issuer = _configuration["Jwt:Issuer"] ?? "IMS.API";
            string audience = _configuration["Jwt:Audience"] ?? "IMS.Clients";
            int expireMinutes = int.TryParse(_configuration["Jwt:ExpireMinutes"], out int mins) ? mins : 120;

            DateTime expiresAtUtc = DateTime.UtcNow.AddMinutes(expireMinutes);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Role, user.Role)
            };

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role,
                ExpiresAtUtc = expiresAtUtc
            };
        }
    }
}
