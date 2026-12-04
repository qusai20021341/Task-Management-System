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

    }
}
