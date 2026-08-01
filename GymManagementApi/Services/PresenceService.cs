using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Attendance;
using GymManagementApi.DTOs.Common;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services
{
    public interface IPresenceService
    {
        Task<ApiResponse<PaginatedResponse<PresenceResponseDto>>> ListAsync(PresenceListQuery query);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<PresenceResponseDto>> CheckInAsync(int memberCode);
    }

    public class PresenceService : IPresenceService
    {
        private readonly AppDbContext _db;

        public PresenceService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ApiResponse<PaginatedResponse<PresenceResponseDto>>> ListAsync(PresenceListQuery query)
        {
            var records = _db.Attendances
                .Include(a => a.Member).ThenInclude(m => m!.Package)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                records = records.Where(a => (a.Member != null && a.Member.Name.Contains(s)));
            }

            if (query.Gender is "male" or "female")
            {
                var genderEnum = Enum.Parse<Gender>(query.Gender);
                records = records.Where(a => a.Member != null && a.Member.Gender == genderEnum);
            }

            if (!string.IsNullOrWhiteSpace(query.SubscriptionType))
            {
                records = records.Where(a => a.Member != null &&
                    (a.Member.Package != null && a.Member.Package.Name.Contains(query.SubscriptionType)));
            }

            // Spec: date defaults to today if omitted
            var targetDate = !string.IsNullOrWhiteSpace(query.Date) && DateOnly.TryParse(query.Date, out var parsed)
                ? parsed
                : DateOnly.FromDateTime(DateTime.UtcNow);
            records = records.Where(a => a.AttendanceDate == targetDate);

            var total = await records.CountAsync();

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var items = await records
                .OrderByDescending(a => a.CreatedAt)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(p => ToDto(p,today))
                .ToListAsync();

            if(!items.Any())
                return ApiResponse<PaginatedResponse<PresenceResponseDto>>.MessageOnly("There is no attendence with this criteria");

            var paginated = new PaginatedResponse<PresenceResponseDto>(query.Page, query.PageSize, total, items);

            return ApiResponse<PaginatedResponse<PresenceResponseDto>>.Ok(paginated);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var record = await _db.Attendances.FindAsync(id);
            if (record is null) return ApiResponse<bool>.MessageOnly("This member attendence not exist");

            _db.Attendances.Remove(record);
            await _db.SaveChangesAsync();
            return ApiResponse<bool>.Ok(true,"The attendence has been deleted");
        }

        public async Task<ApiResponse<PresenceResponseDto>> CheckInAsync(int memberCode)
        {
            var member = await _db.Members.Include(m => m.Package)
                .FirstOrDefaultAsync(m => m.Id == memberCode);
               if(member is null)
                return ApiResponse<PresenceResponseDto>.MessageOnly("No member found with this code");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (member.SubscriptionEndDate < today)
                return ApiResponse<PresenceResponseDto>.Error("This member's subscription has expired");

            var alreadyCheckedIn = await _db.Attendances.AnyAsync(a => a.MemberId == member.Id && a.AttendanceDate == today);
            if (alreadyCheckedIn)
                return ApiResponse<PresenceResponseDto>.Error("This member has already checked in today");

            var record = new Attendance
            {
                MemberId = member.Id,
                CheckInTime = TimeOnly.FromDateTime(DateTime.Now),
                AttendanceDate = today,
                CreatedAt = DateTime.UtcNow
            };

            _db.Attendances.Add(record);
            if( await _db.SaveChangesAsync() <=0 )
                return ApiResponse<PresenceResponseDto>.Error("Check In problem, try agin");

            record.Member = member;
            return ApiResponse<PresenceResponseDto>.Ok(ToDto(record, today),"Member check in has been done");
        }

        private static PresenceResponseDto ToDto(Attendance a, DateOnly today)
        {
            var status = a.Member?.ComputeStatus(today) ?? MemberStatus.expired;
            return new PresenceResponseDto
            {
                Id = a.Id,
                MemberCode = a.MemberId,
                Name = a.Member?.Name ?? string.Empty,
                Gender = a.Member?.Gender.ToString() ?? string.Empty,
                Package = a.Member?.Package?.Name ?? string.Empty,
                Date = a.AttendanceDate.ToString("yyyy-MM-dd"),
                Time = a.CheckInTime.ToString("HH:mm"),
                CreatedAt = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                Status = status.ToString()//ArabicText.ForMemberStatus(status)
            };
        }
    }
}
