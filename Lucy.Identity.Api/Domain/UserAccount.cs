namespace Lucy.Identity.Api.Domain;

public sealed class UserAccount
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Email { get; init; }
    public required string DisplayName { get; set; }
    public required string PasswordHash { get; init; }
    public AccountRole Role { get; set; } = AccountRole.Lucy;
    public string? AvatarPersona { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
