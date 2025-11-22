using BlockingDemoApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlockingDemoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly IDatabaseService _db;
        private readonly IExternalApiService _api;

        public DataController(IDatabaseService db, IExternalApiService api)
        {
            _db = db;
            _api = api;
        }

        [HttpGet("blocking-demo")]
        public IActionResult GetBlocking()
        {
            var dbResult = _db.GetData();
            var apiResult = _api.GetStatus();

            return Ok(new
            {
                DatabaseResult = dbResult,
                ExternalApiStatus = apiResult
            });
        }
    }
}
