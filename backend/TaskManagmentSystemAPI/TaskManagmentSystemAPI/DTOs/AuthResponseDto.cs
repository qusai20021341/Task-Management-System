using TMS.BLL.DTOs;

namespace TaskManagmentSystemAPI.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public UserDto User { get; set; } = null!;
    }

    public class RefreshRequestDto
    {
        public string RefreshToken { get; set; } = null!;
    }
}
