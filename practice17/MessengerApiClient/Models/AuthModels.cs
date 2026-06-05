namespace MessengerApiClient.Models
{
    public class LoginRequest
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

    public class TokenResponse
    {
        public string Token { get; set; }
    }
}