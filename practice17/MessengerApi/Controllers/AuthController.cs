using Microsoft.AspNetCore.Mvc;

namespace MessengerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        public static List<User> Users = new();

        public static Dictionary<string, string> Tokens = new();

        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            if (Users.Any(u => u.Login == request.Login))
            {
                return BadRequest("Пользователь уже существует");
            }

            Users.Add(new User
            {
                Login = request.Login,
                Password = request.Password
            });

            return Ok("Пользователь зарегистрирован");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = Users.FirstOrDefault(
                u => u.Login == request.Login &&
                     u.Password == request.Password
            );

            if (user == null)
            {
                return Unauthorized("Неверный логин или пароль");
            }

            string token = Guid.NewGuid().ToString();

            Tokens[token] = user.Login;

            return Ok(new TokenResponse
            {
                Token = token
            });
        }
    }

    public class User
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

    public class LoginRequest
    {
        public string Login { get; set; }

        public string Password { get; set; }
    }

    public class TokenResponse
    {
        public string Token { get; set; }
    }
}