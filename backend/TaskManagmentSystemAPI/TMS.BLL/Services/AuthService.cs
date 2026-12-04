using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Mappers;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public AuthService(IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<UserDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmail(dto.Email);
            if (user == null)
                return null;
            bool validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!validPassword)
                return null;

            return UserMapper.ToUserDto(user);
        }

        public async Task<UserDto?> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmail(dto.Email);

            if (existingUser != null)
                return null;

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Username=dto.Username,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);

            return UserMapper.ToUserDto(user);
        }

        public async Task<string> GenerateRefreshTokenAsync(int userId)
        {
            var rawToken = GenerateRefreshToken();

            await _refreshTokenRepository.AddAsync(new RefreshToken
            {
                UserId = userId,
                TokenHash = HashToken(rawToken),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            });

            return rawToken;
        }

        public async Task<UserDto?> ValidateRefreshTokenAsync(string rawRefreshToken)
        {
            var stored = await _refreshTokenRepository.GetByTokenHashAsync(HashToken(rawRefreshToken));

            if (stored == null || stored.RevokedAt != null || stored.ExpiresAt < DateTime.UtcNow)
                return null;

            var user = await _userRepository.GetByIdAsync(stored.UserId);
            return user == null ? null : UserMapper.ToUserDto(user);
        }

        public async Task<string?> RotateRefreshTokenAsync(string rawRefreshToken)
        {
            var stored = await _refreshTokenRepository.GetByTokenHashAsync(HashToken(rawRefreshToken));

            if (stored == null || stored.RevokedAt != null || stored.ExpiresAt < DateTime.UtcNow)
                return null;

            var newRawToken = GenerateRefreshToken();
            var newHash = HashToken(newRawToken);

            stored.RevokedAt = DateTime.UtcNow;
            stored.ReplacedByTokenHash = newHash;
            await _refreshTokenRepository.UpdateAsync(stored);

            await _refreshTokenRepository.AddAsync(new RefreshToken
            {
                UserId = stored.UserId,
                TokenHash = newHash,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            });

            return newRawToken;
        }

        public async Task RevokeRefreshTokenAsync(string rawRefreshToken)
        {
            var stored = await _refreshTokenRepository.GetByTokenHashAsync(HashToken(rawRefreshToken));

            if (stored != null && stored.RevokedAt == null)
            {
                stored.RevokedAt = DateTime.UtcNow;
                await _refreshTokenRepository.UpdateAsync(stored);
            }
        }

        private static string GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }

        private static string HashToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}