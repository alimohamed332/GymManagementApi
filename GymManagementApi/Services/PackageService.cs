using AutoMapper;
using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Common;
using GymManagementApi.DTOs.Packages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services;

public class PackageConflictException : Exception
{
    public PackageConflictException(string message) : base(message) { }
}

public interface IPackageService
{
    Task<ApiResponse<List<PackageResponseDto>>> ListAsync(PaginationQuery query);
    Task<ApiResponse<PackageResponseDto>> CreateAsync(PackageRequestDto dto);
    Task<ApiResponse<PackageResponseDto>> UpdateAsync(int id, PackageRequestDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}

public class PackageService : IPackageService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public PackageService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<PackageResponseDto>>> ListAsync([FromQuery] PaginationQuery query)
    {
        //var total = await _db.Packages.CountAsync();
        var items = await _db.Packages
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(p => _mapper.Map<PackageResponseDto>(p))
            .ToListAsync();
        if (!items.Any())
            return ApiResponse<List<PackageResponseDto>>.MessageOnly("There is no packages yet. add one");

        return ApiResponse<List<PackageResponseDto>>.Ok(items, "Packages retrieved successfully");
    }
    public async Task<ApiResponse<PackageResponseDto>> CreateAsync(PackageRequestDto dto)
    {
        var package = _mapper.Map<Package>(dto);

        _db.Packages.Add(package);
        if (await _db.SaveChangesAsync() <= 0)
            return ApiResponse<PackageResponseDto>.Error("Problem has been occurred during saving the data");

        return ApiResponse<PackageResponseDto>.Ok(_mapper.Map<PackageResponseDto>(package),"Package has been created");
    }

    public async Task<ApiResponse<PackageResponseDto>> UpdateAsync(int id, PackageRequestDto dto)
    {
        var package = await _db.Packages.FindAsync(id);
        if (package is null) 
            return ApiResponse<PackageResponseDto>.Error("There is no package with this id");

        // TODO(Members module): spec requires 409 "Cannot edit a package with active
        // subscribers" here. Add once Member exists:
        //   if (await _db.Members.AnyAsync(m => m.PackageId == id && m.Status == MemberStatus.active))
        //       throw new PackageConflictException("Cannot edit a package with active subscribers");
        package.Name = dto.Name;
        package.Price = dto.Price;
        package.DurationDays = dto.DurationDays;
        package.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ApiResponse<PackageResponseDto>.Ok(_mapper.Map<PackageResponseDto>(package),"Package updated successfully");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var package = await _db.Packages.FindAsync(id);
        if (package is null) 
            return ApiResponse<bool>.Error("There is no package with this id"); ;

        // TODO(Members module): spec requires 409 "Cannot delete a package that has
        // active or past subscribers" here. Add once Member/Payment exist:
        //   if (await _db.Members.AnyAsync(m => m.PackageId == id) ||
        //       await _db.Payments.AnyAsync(p => p.PackageId == id))
        //       throw new PackageConflictException("Cannot delete a package that has active or past subscribers");

        // Spec: 409 "Cannot delete a package that has active or past subscribers"
        var hasAnySubscribers = await _db.Members.AnyAsync(m => m.PackageId == id)
            || await _db.Payments.AnyAsync(p => p.PackageId == id);
        if (hasAnySubscribers)
            throw new PackageConflictException("Cannot delete a package that has active or past subscribers");
        _db.Packages.Remove(package);
        await _db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true,"Package has been deleted"); ;
    }

}
