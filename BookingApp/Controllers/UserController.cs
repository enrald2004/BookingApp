using BookingApp.DTOs.UserDtos;
using BookingApp.Services.UserService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // të gjitha endpoint-et kërkojnë login (JWT)
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        // ✅ Merr të gjithë user-at (vetëm admin)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // ✅ Merr user sipas ID
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")] // vetëm admin
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with id {Id} not found", id);
                return NotFound();
            }
            return Ok(user);
        }

        // ✅ Merr user sipas role (p.sh. Admin ose User)
        [HttpGet("role/{role}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsersByRole(string role)
        {
            var users = await _userService.GetUsersByRoleAsync(role);
            return Ok(users);
        }

        // ✅ Merr numrin total të user-ave
        [HttpGet("count")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserCount()
        {
            var count = await _userService.GetUserCountAsync();
            return Ok(new { TotalUsers = count });
        }

        // ✅ Merr numrin e user-ave sipas rolit
        [HttpGet("count/{role}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserCountByRole(string role)
        {
            var count = await _userService.GetUserCountByRoleAsync(role);
            return Ok(new { Role = role, Count = count });
        }

        // ✅ Përditëso user
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserDto userDto)
        {
            var updatedUser = await _userService.UpdateUserAsync(id, userDto);
            if (updatedUser == null)
            {
                _logger.LogWarning("User with id {Id} not found for update", id);
                return NotFound();
            }
            return Ok(updatedUser);
        }

        // ✅ Fshi user
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                _logger.LogWarning("User with id {Id} not found for delete", id);
                return NotFound();
            }
            return NoContent();
        }
    }
}
