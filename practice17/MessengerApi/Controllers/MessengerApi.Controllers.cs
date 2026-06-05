using Microsoft.AspNetCore.Mvc;

namespace MessengerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private static List<Message> _messages = new();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_messages);
        }

        [HttpPost]
        public IActionResult Post(SendMessageRequest request)
        {
            if (!AuthController.Tokens.ContainsKey(request.Token))
            {
                return Unauthorized("Неверный токен");
            }

            string login =
                AuthController.Tokens[request.Token];

            _messages.Add(new Message
            {
                Id = _messages.Count + 1,
                UserName = login,
                Text = request.Message,
                CreatedAt = DateTime.Now
            });

            return Ok();
        }
    }

    public class SendMessageRequest
    {
        public string Message { get; set; }

        public string Token { get; set; }
    }

    public class Message
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string Text { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}