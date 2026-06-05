using MessengerApiClient.Models;
using Newtonsoft.Json;
using System.Text;

namespace MessengerApiClient
{
    public class MessageApiService
    {
        private readonly HttpClient _httpClient;

        // Укажите адрес вашего API
        private const string BASE_URL = "https://localhost:7078/api/messages";

        public MessageApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<MessageModel>> GetMessagesAsync()
        {
            HttpResponseMessage response = await _httpClient.GetAsync(BASE_URL);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<List<MessageModel>>(json);
        }

        public async Task SendMessageAsync(MessageModel message)
        {
            string json = JsonConvert.SerializeObject(message);

            StringContent content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response = await _httpClient.PostAsync(BASE_URL, content);

            response.EnsureSuccessStatusCode();
        }
    }
}