using Shared.Models;
using System.Net.Http.Json;

namespace Bot.Services
{
    public class ApiClient(HttpClient http)
    {
        public async Task<UserDto?> GetUserAsync(long telegramId)
        {
            var response = await http.GetAsync($"api/users/{telegramId}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<UserDto>();
        }

        public async Task EnsureUserCreatedAsync(long telegramId, string username, string? firstName)
        {
            var request = new CreateUserRequest(telegramId, username, firstName);
            await http.PostAsJsonAsync("api/users", request);
        }
    }
}
