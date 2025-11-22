namespace AsyncDemoApi.Services
{
    public interface IExternalApiService
    {
        Task<string> GetStatusAsync();
    }
}
