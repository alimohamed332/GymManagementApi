using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Payment;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<PaymentResponseDto>>>> List([FromQuery] PaymentListQuery query)
        {
            var result = await _paymentService.ListAsync(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(int id)
        {
            var deleted = await _paymentService.DeleteAsync(id);
            if (!deleted.Success)
                return BadRequest(deleted);

            return Ok(deleted);
        }
    }
}
