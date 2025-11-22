using AsyncDemoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AsyncDemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly IDatabaseService _databaseService;
        private readonly IExternalApiService _externalApiService;

        public DataController(
            IDatabaseService databaseService,
            IExternalApiService externalApiService)
        {
            _databaseService = databaseService;
            _externalApiService = externalApiService;
        }

        [HttpGet("async-demo")]
        public async Task<IActionResult> GetDataAsync()
        {
            var dbTask = _databaseService.GetDataAsync();
            var apiTask = _externalApiService.GetStatusAsync();

            await Task.WhenAll(dbTask, apiTask);

            return Ok(new
            {
                DatabaseResult = dbTask.Result,
                ExternalApiStatus = apiTask.Result
            });
        }
    }
}
