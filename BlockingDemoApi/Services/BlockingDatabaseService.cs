using System.Threading;

namespace BlockingDemoApi.Services
{
    public class BlockingDatabaseService : IDatabaseService
    {
        public string GetData()
        {
            // Simulate blocking database call
            Thread.Sleep(800); // BLOCK for 800 ms
            return $"Blocking DB result at {DateTime.Now:HH:mm:ss.fff}";
        }
    }
}
