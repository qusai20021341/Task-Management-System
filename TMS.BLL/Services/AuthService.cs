using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;
using TMS.BLL.Mappers;
using TMS.BLL.Services.Interfaces;
using TMS.DAL.Entities;
using TMS.DAL.Repositories.Interfaces;

namespace TMS.BLL.Services
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepository;
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);

            return UserMapper.ToUserDto(user);
        }
    }
}
