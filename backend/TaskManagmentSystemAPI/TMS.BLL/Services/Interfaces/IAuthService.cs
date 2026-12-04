using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMS.BLL.DTOs;

namespace TMS.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto?> LoginAsync(LoginDto dto);
        Task<UserDto?> RegisterAsync(RegisterDto dto);
        Task<string> GenerateRefreshTokenAsync(int userId);
        Task<UserDto?> ValidateRefreshTokenAsync(string rawRefreshToken);
        Task<string?> RotateRefreshTokenAsync(string rawRefreshToken);
        Task RevokeRefreshTokenAsync(string rawRefreshToken);

    }
}
