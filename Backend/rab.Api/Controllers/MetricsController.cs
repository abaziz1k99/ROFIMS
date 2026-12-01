using Microsoft.AspNetCore.Mvc;
using rab.Api.Models;
using rab.Api.Services;

namespace rab.Api.Controllers
{
    [Route("rab/api/[controller]")]
    [ApiController]
    public class MetricsController : ControllerBase
    {
        private readonly SystemMetricsService _metricsService;

        public MetricsController(SystemMetricsService metricsService)
        {
            _metricsService = metricsService;
        }

        [HttpGet]
        public ActionResult<SystemMetrics> Get()
        {
            return Ok(_metricsService.GetMetrics());
        }
    }
}
