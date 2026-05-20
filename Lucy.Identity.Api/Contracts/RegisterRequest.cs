using Lucy.Identity.Api.Domain;

namespace Lucy.Identity.Api.Contracts;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string DisplayName,
    AccountRole Role = AccountRole.Lucy,
    string? AvatarPersona = null);
