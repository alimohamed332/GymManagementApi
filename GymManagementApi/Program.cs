using System.Text;
using AutoMapper;
using GymManagementApi.Data;
using GymManagementApi.Data.Entities;
using GymManagementApi.DTOs.Common;
using GymManagementApi.Helpers;
using GymManagementApi.Middleware;
using GymManagementApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- Database (SQLite) ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- DI ---
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IPackageService, PackageService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IPresenceService, PresenceService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();


builder.Services.AddAutoMapper(typeof(MappingProfiles));
// --- Controllers + 422 envelope override ---
// By default, invalid ModelState returns ASP.NET's own ProblemDetails shape.
// The spec wants { success:false, message:"Validation failed", errors: {...} } instead.
builder.Services.AddControllers();
//builder.Services.Configure<ApiBehaviorOptions>(options =>
//{
//    options.InvalidModelStateResponseFactory = context =>
//    {
//        var errors = context.ModelState
//            .Where(kvp => kvp.Value?.Errors.Count > 0)
//            .ToDictionary(
//                kvp => char.ToLowerInvariant(kvp.Key[0]) + kvp.Key[1..],
//                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
//            );

//        return new UnprocessableEntityObjectResult(new ApiErrorResponse
//        {
//            Message = "Validation failed",
//            Errors = errors
//        });
//    };
//});

#region JWT Authentication
var jwtSecret = builder.Configuration["Jwt:Secret"]
?? throw new InvalidOperationException("Jwt:Secret is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30)
    };

    // 401 body matching the spec instead of ASP.NET's default empty 401.
    //options.Events = new JwtBearerEvents
    //{
    //    OnChallenge = async context =>
    //    {
    //        context.HandleResponse();
    //        context.Response.StatusCode = 401;
    //        context.Response.ContentType = "application/json";
    //        await context.Response.WriteAsJsonAsync(new ApiErrorResponse
    //        {
    //            Message = "Missing or invalid authentication token"
    //        });
    //    }
    //};
});
builder.Services.AddAuthorization();

#endregion

    #region Swagger (with JWT support, handy while building module by module)
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header
        });
        c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
        });
    });
    #endregion

    var app = builder.Build();

    // --- Migrate + seed on startup ---
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        await DbSeeder.SeedAsync(db, hasher);
    }

    //if (app.Environment.IsDevelopment())
    //{
    app.UseSwagger();
    app.UseSwaggerUI();
    //}

    //app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();