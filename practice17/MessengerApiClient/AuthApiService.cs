using MessengerApiClient.Models;
using Newtonsoft.Json;
using System.Text;

namespace MessengerApiClient
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        private const string BASE_URL =
            "https://localhost:7078/api/auth";

        public AuthApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task RegisterAsync(
            string login,
            string password)
        {
            var request = new RegisterRequest
            {
                Login = login,
                Password = password
            };

            string json =
                JsonConvert.SerializeObject(request);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response =
                await _httpClient.PostAsync(
                    $"{BASE_URL}/register",
                    content
                );

            response.EnsureSuccessStatusCode();
        }

        public async Task<string> LoginAsync(
            string login,
            string password)
        {
            var request = new LoginRequest
            {
                Login = login,
                Password = password
            };

            string json =
                JsonConvert.SerializeObject(request);

            var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            HttpResponseMessage response =
                await _httpClient.PostAsync(
                    $"{BASE_URL}/login",
                    content
                );

            response.EnsureSuccessStatusCode();

            string result =
                await response.Content.ReadAsStringAsync();

            var token =
                JsonConvert.DeserializeObject<TokenResponse>(result);

            return token.Token;
        }
    }
}