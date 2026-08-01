using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Member;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<MemberResponseDto>>>> List([FromQuery] MemberListQuery query)
        {
            var result = await _memberService.ListAsync(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<MemberResponseDto>>> Create([FromBody] MemberRequestDto dto)
        {
             var result = await _memberService.CreateAsync(dto);
            if(!result.Success) 
                return BadRequest(result);
             return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<MemberResponseDto>>> Update(int id, [FromBody] MemberRequestDto dto)
        {
             var result = await _memberService.UpdateAsync(id, dto);
            if (!result.Success)
                return BadRequest(result);
             return Ok(result);
        }

        [HttpPost("{id}/renew")]
        public async Task<IActionResult> Renew(int id, [FromBody] RenewMemberRequestDto dto)
        {
             var result = await _memberService.RenewAsync(id, dto);
            if (!result.Success)
                return BadRequest(result);

             return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var deleted = await _memberService.DeleteAsync(id);
            if (!deleted.Success)
                return BadRequest(deleted);

            return Ok(deleted);
        }
    }
}
