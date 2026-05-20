using Lucy.Identity.Api.Domain;

namespace Lucy.Identity.Api.Contracts;

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UserProfileResponse User);

public sealed record UserProfileResponse(
    Guid Id,
    string Email,
    string DisplayName,
    AccountRole Role,
    string? AvatarPersona,
    DateTimeOffset CreatedAt);
