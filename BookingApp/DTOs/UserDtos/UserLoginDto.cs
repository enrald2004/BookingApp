namespace BookingApp.DTOs.UserDtos
{
    public class UserLoginDto
    {
        public string UsernameOrEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

    }
}
