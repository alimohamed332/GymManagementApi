using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Packages;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers;

[ApiController]
[Route("api/packages")]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly IPackageService _packageService;

    public PackagesController(IPackageService packageService)
    {
        _packageService = packageService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PackageResponseDto>>>> List([FromQuery] PaginationQuery query)
    {
        var result = await _packageService.ListAsync(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PackageResponseDto>>> Create([FromBody] PackageRequestDto dto)
    {
        var result = await _packageService.CreateAsync(dto);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<PackageResponseDto>>> Update(int id, [FromBody] PackageRequestDto dto)
    {
        //try
        //{
            var result = await _packageService.UpdateAsync(id, dto);
            if (result is null)
                return BadRequest(result);

            return Ok(result);
        //}
        //catch (PackageConflictException ex)
        //{
          //  return Conflict(new ApiErrorResponse { Message = ex.Message });
        //}
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
    {
        try
        {
            var deleted = await _packageService.DeleteAsync(id);
            if (!deleted.Success)
                return BadRequest(deleted);

            return Ok(deleted);
        }
        catch (PackageConflictException ex)
        {
            return BadRequest(new ApiErrorResponse { Message = ex.Message });
        }
    }
}
