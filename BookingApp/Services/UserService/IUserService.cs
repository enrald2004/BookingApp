using BookingApp.DTOs.UserDtos;

namespace BookingApp.Services.UserService
{
    public interface IUserService
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();

        // përdorim UserRegisterDto për regjistrim
        Task<UserDto> CreateUserAsync(UserRegisterDto registerDto);

        Task<UserDto> UpdateUserAsync(int id, UserDto userDto);
        Task<bool> DeleteUserAsync(int id);

        Task<UserDto> GetUserByUsernameAsync(string username);
        Task<bool> UserExistsAsync(string username);
        Task<bool> UserExistsByEmailAsync(string email);

        Task<UserDto> AuthenticateUserAsync(string usernameOrEmail, string password);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);

        Task<bool> IsUserInRoleAsync(int userId, string role);
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role);

        Task<int> GetUserCountAsync();
        Task<int> GetUserCountByRoleAsync(string role);

        Task<bool> UpdateLastLoginAsync(int userId);
    }
}
