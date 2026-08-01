using AutoMapper;
using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(string email, string password);
    Task<UserDto?> GetUserByIdAsync(string userId);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;

    public AuthService(AppDbContext db, IJwtService jwtService, IPasswordHasher<User> passwordHasher, IMapper mapper)
    {
        _db = db;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
    }

    public async Task<LoginResponseDto?> LoginAsync(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;

        var (token, expiresIn) = _jwtService.GenerateToken(user);

        return new LoginResponseDto
        {
            Token = token,
            TokenType = "Bearer",
            ExpiresIn = expiresIn,
            User = _mapper.Map<UserDto>(user)
        };
    }

    public async Task<UserDto?> GetUserByIdAsync(string userId)
    {
        var user = await _db.Users.FindAsync(userId);
        return user is null ? null : _mapper.Map<UserDto>(user);
    }
}
