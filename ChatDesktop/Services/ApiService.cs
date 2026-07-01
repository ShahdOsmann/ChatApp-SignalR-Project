using ChatDesktop.Models;
using System.Net.Http.Json;

namespace ChatDesktop.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            var handler = new HttpClientHandler();

            // Only for local development
            handler.ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            _httpClient = new HttpClient(handler);

            _httpClient.BaseAddress =
                new Uri("https://localhost:7208/");
        }

        public async Task<LoginResponse?> LoginAsync(
            string email,
            string password)
        {
            var request = new LoginRequest
            {
                Email = email,
                Password = password
            };

            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/auth/login",
                    request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content
                .ReadFromJsonAsync<LoginResponse>();
        }
    }
}