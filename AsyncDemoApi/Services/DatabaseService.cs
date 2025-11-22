namespace AsyncDemoApi.Services
{
    public class DatabaseService : IDatabaseService
    {
        public async Task<string> GetDataAsync()
        {
            // Simulate database delay
            await Task.Delay(800);
            return $"Database result at {DateTime.Now:HH:mm:ss.fff}";
        }
    }
}
