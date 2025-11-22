using System.Net.Http;

namespace BlockingDemoApi.Services
{
    public class BlockingExternalApiService : IExternalApiService
    {
        private readonly HttpClient _client = new HttpClient();

        public string GetStatus()
        {
            // Blocking call to external API (not recommended)
            var task = _client.GetAsync("https://api.github.com");
            task.Wait(); // BLOCK
            var response = task.Result;
            return $"Blocking API status: {response.StatusCode}";
        }
    }
}
