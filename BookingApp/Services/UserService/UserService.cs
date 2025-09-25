using AutoMapper;
using AutoMapper.QueryableExtensions;
using BookingApp.DTOs.UserDtos;
using BookingApp.Models;
using Microsoft.EntityFrameworkCore;
using BookingApp.DBContext;
using System;

namespace BookingApp.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public UserService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            var user = await _db.Users.FindAsync(id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            return await _db.Users
                           .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
                           .ToListAsync();
        }

        public async Task<UserDto> CreateUserAsync(UserRegisterDto registerDto)
        {
            // kontroll nëse ekziston
            if (await _db.Users.AnyAsync(u => u.Username == registerDto.Username || u.Email == registerDto.Email))
                return null;

            var user = _mapper.Map<User>(registerDto);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            user.Role = "User";
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> AuthenticateUserAsync(string usernameOrEmail, string password)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Username == usernameOrEmail || u.Email == usernameOrEmail);

            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            user.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return false;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsUserInRoleAsync(int userId, string role)
        {
            var user = await _db.Users.FindAsync(userId);
            return user != null && user.Role == role;
        }

        public async Task<int> GetUserCountAsync()
        {
            return await _db.Users.CountAsync();
        }

        public async Task<int> GetUserCountByRoleAsync(string role)
        {
            return await _db.Users.CountAsync(u => u.Role == role);
        }
        public async Task<UserDto> UpdateUserAsync(int id, UserDto userDto)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return null;

            _mapper.Map(userDto, user);
            user.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return false;

            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<UserDto> GetUserByUsernameAsync(string username)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await _db.Users.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> UserExistsByEmailAsync(string email)
        {
            return await _db.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role)
        {
            var users = await _db.Users.Where(u => u.Role == role).ToListAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<bool> UpdateLastLoginAsync(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return false;

            user.LastLoginAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return true;
        }

    }
}
