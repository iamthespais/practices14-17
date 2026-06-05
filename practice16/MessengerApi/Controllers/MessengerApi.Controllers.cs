using Microsoft.AspNetCore.Mvc;

namespace MessengerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        private static List<Message> _messages = new List<Message>();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_messages);
        }

        [HttpPost]
        public IActionResult Post(Message message)
        {
            _messages.Add(message);
            return Ok();
        }
    }

    public class Message
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}