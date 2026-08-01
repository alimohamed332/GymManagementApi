using System.ComponentModel.DataAnnotations;

namespace GymManagementApi.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "The email field is required.")]
    [EmailAddress(ErrorMessage = "The email must be a valid email address.")]
    public string Email { get; set; } = default!;

    [Required(ErrorMessage = "The password field is required.")]
    [MinLength(6, ErrorMessage = "The password must be at least 6 characters.")]
    public string Password { get; set; } = default!;
}

public class UserDto
{
    public int Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class LoginResponseDto
{
    public string Token { get; set; } = default!;
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresIn { get; set; }
    public UserDto User { get; set; } = default!;
}
