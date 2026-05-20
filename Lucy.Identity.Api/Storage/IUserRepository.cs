using Lucy.Identity.Api.Domain;

namespace Lucy.Identity.Api.Storage;

public interface IUserRepository
{
    Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken cancellationToken);
    Task<UserAccount> AddAsync(UserAccount user, CancellationToken cancellationToken);
}
