using BookingApp.DTOs.UserDtos;
using BookingApp.Helpers;
using BookingApp.Models;
using BookingApp.Services.UserService;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _config;

        public AuthController(IUserService userService, IConfiguration config)
        {
            _userService = userService;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterDto dto)
        {
            var user = await _userService.CreateUserAsync(dto);
            if (user == null) return BadRequest("Username or email already exists.");
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var user = await _userService.AuthenticateUserAsync(dto.UsernameOrEmail, dto.Password);
            if (user == null) return Unauthorized("Invalid credentials");

            var dbUser = await _userService.GetUserByIdAsync(user.Id);
            var token = JwtHelper.GenerateJwtToken(new User
            {
                Id = dbUser.Id,
                Username = dbUser.Username,
                Email = dbUser.Email,
                Role = dbUser.Role
            }, _config);

            return Ok(new { Token = token, User = dbUser });
        }
    }
}
