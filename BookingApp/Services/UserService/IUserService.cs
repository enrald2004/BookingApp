using BookingApp.DTOs.UserDtos;

namespace BookingApp.Services.UserService
{
    public interface IUserService 
    {
        Task<UserDto> GetUserByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> CreateUserAsync(UserDto userDto);
        Task<UserDto> UpdateUserAsync(int id, UserDto userDto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> DeleteUserAsync(string username);
        Task<UserDto> GetUserByUsernameAsync(string username);
        Task<UserDto> AuthenticateUserAsync(string username, string password);
        Task<UserDto> AuthenticateUserByEmailAsync(string email, string password);
        Task<bool> UserExistsAsync(string username);
        Task<bool> UserExistsByEmailAsync(string email);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<bool> ChangePasswordAsync(string username, string currentPassword, string newPassword);   
        Task<IEnumerable<Product>> GetProductsByUserIdAsync(int userId);
        Task<IEnumerable<Product>> GetProductsByUsernameAsync(string username);
        Task<bool> IsUserInRoleAsync(int userId, string role);
        Task<bool> IsUserInRoleAsync(string username, string role);
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role);
        Task<int> GetUserCountAsync();
        Task<int> GetUserCountByRoleAsync(string role);
        Task<bool> UpdateLastLoginAsync(int userId);
        Task<bool> UpdateLastLoginAsync(string username);



    }
}
