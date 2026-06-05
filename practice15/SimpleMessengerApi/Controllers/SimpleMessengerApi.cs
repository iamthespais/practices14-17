using Microsoft.AspNetCore.Mvc;
using SimpleMessengerApi.Models;

namespace SimpleMessengerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessagesController : ControllerBase
    {
        // Хранилище сообщений
        private static List<Message> messages =
            new List<Message>();

        // Счётчик ID
        private static int nextId = 1;

        // GET: api/messages
        [HttpGet]
        public ActionResult<IEnumerable<Message>> Get()
        {
            return Ok(messages);
        }

        // POST: api/messages
        [HttpPost]
        public ActionResult Post([FromBody] Message message)
        {
            if (string.IsNullOrWhiteSpace(message.UserName))
            {
                return BadRequest("Имя пользователя пустое");
            }

            if (string.IsNullOrWhiteSpace(message.Text))
            {
                return BadRequest("Текст сообщения пустой");
            }

            message.Id = nextId++;

            message.CreatedAt = DateTime.Now;

            messages.Add(message);

            return Ok(message);
        }
    }
}