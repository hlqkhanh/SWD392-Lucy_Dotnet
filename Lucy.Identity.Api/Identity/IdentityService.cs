using System.Text.RegularExpressions;
using Lucy.Identity.Api.Authentication;
using Lucy.Identity.Api.Contracts;
using Lucy.Identity.Api.Domain;
using Lucy.Identity.Api.Storage;

namespace Lucy.Identity.Api.Identity;

public sealed partial class IdentityService
{
    private readonly IUserRepository users;
    private readonly PasswordHasher passwordHasher;
    private readonly JwtTokenService tokenService;

    public IdentityService(IUserRepository users, PasswordHasher passwordHasher, JwtTokenService tokenService)
    {
        this.users = users;
        this.passwordHasher = passwordHasher;
        this.tokenService = tokenService;
    }

    public async Task<IdentityResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var validationError = ValidateRegistration(request);
        if (validationError is not null)
        {
            return IdentityResult<AuthResponse>.Failure("validation_error", validationError);
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existingUser = await users.FindByEmailAsync(normalizedEmail, cancellationToken);
        if (existingUser is not null)
        {
            return IdentityResult<AuthResponse>.Failure("email_exists", "Email is already registered.");
        }

        var user = new UserAccount
        {
            Email = normalizedEmail,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = request.Role,
            AvatarPersona = string.IsNullOrWhiteSpace(request.AvatarPersona) ? null : request.AvatarPersona.Trim()
        };

        await users.AddAsync(user, cancellationToken);
        return IdentityResult<AuthResponse>.Success(CreateAuthResponse(user));
    }

    public async Task<IdentityResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await users.FindByEmailAsync(email, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return IdentityResult<AuthResponse>.Failure("invalid_credentials", "Email or password is incorrect.");
        }

        return IdentityResult<AuthResponse>.Success(CreateAuthResponse(user));
    }

    public async Task<UserProfileResponse?> GetProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await users.FindByIdAsync(userId, cancellationToken);
        return user is null ? null : ToProfile(user);
    }

    private AuthResponse CreateAuthResponse(UserAccount user)
    {
        var (token, expiresAt) = tokenService.CreateToken(user);
        return new AuthResponse(token, expiresAt, ToProfile(user));
    }

    private static UserProfileResponse ToProfile(UserAccount user)
    {
        return new UserProfileResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.Role,
            user.AvatarPersona,
            user.CreatedAt);
    }

    private static string? ValidateRegistration(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || !EmailRegex().IsMatch(request.Email))
        {
            return "A valid email is required.";
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName) || request.DisplayName.Trim().Length < 2)
        {
            return "Display name must contain at least 2 characters.";
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            return "Password must contain at least 8 characters.";
        }

        if (!Enum.IsDefined(request.Role))
        {
            return "Role must be Lucy, Pro, or Super.";
        }

        return null;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();
}
