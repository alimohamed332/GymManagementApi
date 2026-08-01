using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.DashboardStats;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats()
        {
            var result = await _dashboardService.GetStatsAsync();
            return Ok(result);
        }

        [HttpGet("charts")]
        public async Task<ActionResult<ApiResponse<DashboardChartsDto>>> GetCharts()
        {
            var result = await _dashboardService.GetChartsAsync();
            return Ok(result);
        }
    }
}
