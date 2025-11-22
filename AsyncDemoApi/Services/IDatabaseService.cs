namespace AsyncDemoApi.Services
{
    public interface IDatabaseService
    {
        Task<string> GetDataAsync();
    }
}
