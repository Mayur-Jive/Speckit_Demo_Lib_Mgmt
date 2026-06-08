namespace Library.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserName { get; set; } = string.Empty;
    public string? Role { get; set; }

    // Stored password hash (PBKDF2 format: iterations.salt.hash). Nullable for external/SSO users.
    public string? PasswordHash { get; set; }
}