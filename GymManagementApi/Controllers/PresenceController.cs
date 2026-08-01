using GymManagementApi.DTOs.Attendance;
using GymManagementApi.DTOs.Common;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PresenceController : ControllerBase
    {
        private readonly IPresenceService _presenceService;

        public PresenceController(IPresenceService presenceService)
        {
            _presenceService = presenceService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<PresenceResponseDto>>>> List([FromQuery] PresenceListQuery query)
        {
            var result = await _presenceService.ListAsync(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var deleted = await _presenceService.DeleteAsync(id);
            if (!deleted.Success)
                return BadRequest(deleted);
            return Ok(deleted);
        }

        [HttpPost("check-in")]
        public async Task<ActionResult<ApiResponse<PresenceResponseDto>>> CheckIn([FromBody] CheckInRequestDto dto)
        {
             var result = await _presenceService.CheckInAsync(dto.MemberCode);
            if(!result.Success)
                return BadRequest(result);
             return Ok(result);
        }
    }
}
