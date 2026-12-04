using TMS.BLL.DTOs;

namespace TaskManagmentSystemAPI.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(UserDto user);

    }
}
