using System.Net.Http;
using System.Net.Http.Headers;

namespace AsyncDemoApi.Services
{
    public class ExternalApiService : IExternalApiService
    {
        private readonly HttpClient _httpClient;

        public ExternalApiService()
        {
            _httpClient = new HttpClient();
            // Some APIs require a user-agent
            _httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("AsyncDemoApi", "1.0"));
        }

        public async Task<string> GetStatusAsync()
        {
            var response = await _httpClient.GetAsync("https://api.github.com");
            return $"External API status: {response.StatusCode}";
        }
    }
}
