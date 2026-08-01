using AutoMapper;
using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Payment;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services
{
    public interface IPaymentService
    {
        Task<ApiResponse<PaginatedResponse<PaymentResponseDto>>> ListAsync(PaymentListQuery query);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }

    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public PaymentService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<ApiResponse<PaginatedResponse<PaymentResponseDto>>> ListAsync(PaymentListQuery query)
        {
            var payments = _db.Payments
                .Include(p => p.Member)
                .Include(p => p.Package)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                payments = payments.Where(p => (p.Member != null && p.Member.Name.Contains(s)));
            }

            if (query.Gender is "male" or "female")
            {
                var genderEnum = Enum.Parse<Gender>(query.Gender);
                payments = payments.Where(p => p.Member != null && p.Member.Gender == genderEnum);
            }

            if (query.TransactionType is "new_subscription" or "renewal")
            {
                var typeEnum = Enum.Parse<TransactionType>(query.TransactionType);
                payments = payments.Where(p => p.Type == typeEnum);
            }

            if (!string.IsNullOrWhiteSpace(query.Date) && DateOnly.TryParse(query.Date, out var exactDate))
            {
                payments = payments.Where(p => p.PaymentDate == exactDate);
            }

            var total = await payments.CountAsync();

            var items = await payments
                .OrderByDescending(p => p.CreatedAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => ToDto(p))
                .ToListAsync();
            if(!items.Any())
                return ApiResponse<PaginatedResponse<PaymentResponseDto>>.MessageOnly("No payments with this criteria");

            var paginated = new PaginatedResponse<PaymentResponseDto>(query.Page, query.PageSize, total, items);

            return ApiResponse<PaginatedResponse<PaymentResponseDto>>.Ok(paginated,"Payments has been retrieved");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var payment = await _db.Payments.FindAsync(id);
            if (payment is null) return ApiResponse<bool>.MessageOnly("Payment not found");

            _db.Payments.Remove(payment);
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true);
        }

        private static PaymentResponseDto ToDto(Payment p) => new()
        {
            Id = p.Id,
            SubscriberCode = p.MemberId,
            SubscriberName = p.Member?.Name ?? string.Empty,
            Gender = p.Member?.Gender.ToString() ?? string.Empty,
            Type = p.Type.ToString(),
            PackageName = p.Package?.Name ?? string.Empty,
            TransactionType = p.Type.ToString(),
            Amount = p.Amount,
            Date = p.PaymentDate.ToString("yyyy-MM-dd"),
            Time = p.CreatedAt.ToString("HH:mm"),
            CreatedAt = p.CreatedAt.ToString("yyyy-MM-ddTHH:mm:sszzz")
        };
    }
}
