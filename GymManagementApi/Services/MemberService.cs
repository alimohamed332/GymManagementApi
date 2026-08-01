using AutoMapper;
using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Member;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services
{

    public interface IMemberService
    {
        Task<ApiResponse<PaginatedResponse<MemberResponseDto>>> ListAsync(MemberListQuery query);
        Task<ApiResponse<MemberResponseDto>> CreateAsync(MemberRequestDto dto);
        Task<ApiResponse<MemberResponseDto>> UpdateAsync(int id, MemberRequestDto dto);
        Task<ApiResponse<MemberResponseDto>> RenewAsync(int id, RenewMemberRequestDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
    public class MemberService : IMemberService
    {
        private readonly AppDbContext _db;
        private readonly IMapper _mapper;

        public MemberService(AppDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<ApiResponse<PaginatedResponse<MemberResponseDto>>> ListAsync(MemberListQuery query)
        {
            var members = _db.Members.Include(m => m.Package).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var s = query.Search.Trim();
                members = members.Where(m => m.Name.Contains(s) || m.Phone.Contains(s));
            }

            if (query.Gender is "male" or "female")
            {
                var genderEnum = Enum.Parse<Gender>(query.Gender);
                members = members.Where(m => m.Gender == genderEnum);
            }

            if (!string.IsNullOrWhiteSpace(query.SubscriptionType))
            {
                members = members.Where(m => (m.Package != null && m.Package.Name.Contains(query.SubscriptionType)));
            }

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // status filter is applied after pulling to memory-comparable form since it's derived, not stored
            var all = await members.ToListAsync();

            var filtered = query.Status switch
            {
                "active" => all.Where(m => m.SubscriptionEndDate >= today),
                "inactive" or "expired" => all.Where(m => m.SubscriptionEndDate < today),
                _ => all.AsEnumerable()
            };

            var filteredList = filtered.OrderBy(m => m.Id).ToList();
            var total = filteredList.Count;

            var page = filteredList
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(m => _mapper.Map<MemberResponseDto>(m))
                .ToList();

            if(!page.Any())
            {
                return ApiResponse<PaginatedResponse<MemberResponseDto>>.MessageOnly("No members found for the given criteria.");
            }

            var paginatedResponse = new PaginatedResponse<MemberResponseDto>(query.Page, query.PageSize, total, page);

            return ApiResponse<PaginatedResponse<MemberResponseDto>>.Ok(paginatedResponse);
        }

        public async Task<ApiResponse<MemberResponseDto>> CreateAsync(MemberRequestDto dto)
        {
            var package = await _db.Packages.FindAsync(dto.PackageId);

            if(package is null)
                return ApiResponse<MemberResponseDto>.Error("The package not found");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            var member = _mapper.Map<Member>(dto);
            member.SubscriptionEndDate = today.AddDays(package.DurationDays);

            _db.Members.Add(member);
            await _db.SaveChangesAsync();
            _db.Payments.Add(new Payment
            {
                MemberId = member.Id,
                PackageId = package.Id,
                Amount = package.Price,
                Type = TransactionType.new_subscription,
                PaymentDate = today,
                CreatedAt = DateTime.UtcNow
            });

            if (await _db.SaveChangesAsync() <= 0)
                return ApiResponse<MemberResponseDto>.Error("Problem ocurred while data saving try agin");

            member.Package = package;
            return ApiResponse<MemberResponseDto>.Ok(_mapper.Map<MemberResponseDto>(member),"Member has been added");
        }

        public async Task<ApiResponse<MemberResponseDto>> UpdateAsync(int id, MemberRequestDto dto)
        {
            var member = await _db.Members.Include(m => m.Package).FirstOrDefaultAsync(m => m.Id == id);

            if (member is null)
                return ApiResponse<MemberResponseDto>.Error("This Member not found");

            member.Name = dto.Name;
            member.Phone = dto.Phone;
            member.Gender = Enum.Parse<Gender>(dto.Gender);
            //member.PackageId = member.PackageId;
            member.UpdatedAt = DateTime.UtcNow;

            if (await _db.SaveChangesAsync() <= 0)
                return ApiResponse<MemberResponseDto>.Error("Problem ocurred while data saving try agin");


            return ApiResponse<MemberResponseDto>.Ok(_mapper.Map<MemberResponseDto>(member),"Member has been updated");
        }

        public async Task<ApiResponse<MemberResponseDto>> RenewAsync(int id, RenewMemberRequestDto dto)
        {
            var member = await _db.Members.FirstOrDefaultAsync(m => m.Id == id);
            if (member is null)
                return ApiResponse<MemberResponseDto>.Error("This Member not found");

            var package = await _db.Packages.FindAsync(dto.PackageId);
                if (package is null)
                return ApiResponse<MemberResponseDto>.Error("This package not found");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            // Still active: extend from the current end date. Already expired: reset from today.
            var baseDate = member.SubscriptionEndDate >= today ? member.SubscriptionEndDate : today;

            member.PackageId = package.Id;
            member.SubscriptionStartDate = today;/////////////////////////
            member.SubscriptionEndDate = baseDate.AddDays(package.DurationDays);
            member.UpdatedAt = DateTime.UtcNow;

            _db.Payments.Add(new Payment
            {
                MemberId = member.Id,
                PackageId = package.Id,
                Amount = package.Price,
                Type = TransactionType.renewal,
                PaymentDate = today,
                CreatedAt = DateTime.UtcNow
            });

            if (await _db.SaveChangesAsync() <= 0)
                return ApiResponse<MemberResponseDto>.Error("Problem ocurred while data saving try agin");

            member.Package = package;
            return ApiResponse<MemberResponseDto>.Ok(_mapper.Map<MemberResponseDto>(member), "Member subscribtion has been updated");
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var member = await _db.Members.FindAsync(id);
            if (member is null) return ApiResponse<bool>.MessageOnly("This member not found");

            _db.Members.Remove(member); // cascades no / set null to Payments/Attendance per FK config
            if( await _db.SaveChangesAsync() <= 0)
                return ApiResponse<bool>.Error("Problem ocurred while data saving try agin");

            return ApiResponse<bool>.Ok(true,"The member has been deleted");
        }       
    }
}
