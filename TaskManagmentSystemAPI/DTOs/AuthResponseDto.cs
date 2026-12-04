using TMS.BLL.DTOs;

namespace TaskManagmentSystemAPI.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public UserDto User { get; set; } = null!;
    }
}
