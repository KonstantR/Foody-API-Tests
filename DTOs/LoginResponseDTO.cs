namespace Foody.API.Tests.DTOs
{
    public class LoginResponseDTO
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
    }
}

