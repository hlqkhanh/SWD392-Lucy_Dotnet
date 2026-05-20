using System.Text.Json;
using Microsoft.Extensions.Options;
using Lucy.Identity.Api.Domain;

namespace Lucy.Identity.Api.Storage;

public sealed class FileUserRepository : IUserRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string filePath;
    private readonly SemaphoreSlim gate = new(1, 1);

    public FileUserRepository(IOptions<FileUserStoreOptions> options, IWebHostEnvironment environment)
    {
        var configuredPath = options.Value.FilePath;
        filePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);
    }

    public async Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var users = await ReadUsersAsync(cancellationToken);
            return users.FirstOrDefault(user => user.Id == id);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var normalizedEmail = NormalizeEmail(email);
            var users = await ReadUsersAsync(cancellationToken);
            return users.FirstOrDefault(user => NormalizeEmail(user.Email) == normalizedEmail);
        }
        finally
        {
            gate.Release();
        }
    }

    public async Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var users = await ReadUsersAsync(cancellationToken);
            if (users.Any(existing => NormalizeEmail(existing.Email) == NormalizeEmail(user.Email)))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            users.Add(user);
            await WriteUsersAsync(users, cancellationToken);
            return user;
        }
        finally
        {
            gate.Release();
        }
    }

    private async Task<List<UserAccount>> ReadUsersAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<List<UserAccount>>(stream, JsonOptions, cancellationToken) ?? [];
    }

    private async Task WriteUsersAsync(List<UserAccount> users, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, users, JsonOptions, cancellationToken);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }
}
