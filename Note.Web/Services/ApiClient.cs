using Note.Web.Handlers;
using Note.Web.Models;

namespace Note.Web.Services
{
    public class ApiClient
    {
        private readonly HttpClient _client;
        public ApiClient(HttpClient client)
        {
            _client = client;
        }
        public async Task<T?> GetAsync<T>(string url)
        {
            var response = await _client.GetFromJsonAsync<ApiResponse<T>>(url);
            return response.Data;
        }

        public async Task<ApiResponse<T>?> PostAsync<T>(string url, object data, bool requiresAuth = true)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = JsonContent.Create(data)
            };

            if (!requiresAuth)
                request.Options.Set(JwtAuthenticationHandler.SkipAuthenticationKey, true);

            var result = await _client.SendAsync(request);
            var response = await result.Content.ReadFromJsonAsync<ApiResponse<T>>();
            return response;
        }
        public async Task DeleteAsync(string url)
        {
            await _client.DeleteAsync(url);
        }

        public async Task PutAsync(string url, object data)
        {
            await _client.PutAsJsonAsync(url, data);
        }
    }
}
