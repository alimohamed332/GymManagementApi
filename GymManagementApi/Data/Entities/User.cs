namespace GymManagementApi.Data.Entities;

public enum UserRole
{
    admin,
    staff
}

public class User
{
    public int Id { get; set; } = default!;       // e.g. "USR-01"
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
