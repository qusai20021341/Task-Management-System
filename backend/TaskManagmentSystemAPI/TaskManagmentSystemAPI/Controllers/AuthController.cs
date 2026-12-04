using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaskManagmentSystemAPI.DTOs;
using TaskManagmentSystemAPI.Services.Interfaces;
using TMS.BLL.DTOs;
using TMS.BLL.Services.Interfaces;

namespace TaskManagmentSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        private readonly IAuthService _authService;
        public AuthController(IJwtService jwtService, IAuthService authService)
        {
            _jwtService = jwtService;
            _authService = authService;
        }

        [HttpPost("Login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto?>> Login(LoginDto loginDto)
        {
            var userDto = await _authService.LoginAsync(loginDto);
            if (userDto == null)
            {
                return Unauthorized("Invalid Email or Password");
            }
            var token = _jwtService.GenerateToken(userDto);
            var refreshToken = await _authService.GenerateRefreshTokenAsync(userDto.UserId);
            AuthResponseDto authResponseDto = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                User = userDto,
            };
            return Ok(authResponseDto);
        }

        [HttpPost("Register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AuthResponseDto?>> Register(RegisterDto registerDto)
        {
            var userDto = await _authService.RegisterAsync(registerDto);
            if (userDto == null)
                return Conflict("Register Faild");
            var token = _jwtService.GenerateToken(userDto);
            var refreshToken = await _authService.GenerateRefreshTokenAsync(userDto.UserId);
            AuthResponseDto authResponseDto = new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken,
                User = userDto,
            };
            return StatusCode(StatusCodes.Status201Created, authResponseDto);
        }

        [HttpPost("Refresh")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<AuthResponseDto?>> Refresh(RefreshRequestDto refreshRequestDto)
        {
            var userDto = await _authService.ValidateRefreshTokenAsync(refreshRequestDto.RefreshToken);
            if (userDto == null)
                return Unauthorized("Invalid Refresh Token");

            var newRefreshToken = await _authService.RotateRefreshTokenAsync(refreshRequestDto.RefreshToken);
            if (newRefreshToken == null)
                return Unauthorized("Invalid Refresh Token");

            var token = _jwtService.GenerateToken(userDto);
            AuthResponseDto authResponseDto = new AuthResponseDto
            {
                Token = token,
                RefreshToken = newRefreshToken,
                User = userDto,
            };
            return Ok(authResponseDto);
        }

        [HttpPost("Logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(RefreshRequestDto refreshRequestDto)
        {
            await _authService.RevokeRefreshTokenAsync(refreshRequestDto.RefreshToken);
            return NoContent();
        }
    }
}