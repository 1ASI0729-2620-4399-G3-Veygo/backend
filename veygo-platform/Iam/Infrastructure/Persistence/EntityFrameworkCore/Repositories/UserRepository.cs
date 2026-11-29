using Microsoft.EntityFrameworkCore;
using Veygo.Platform.Iam.Domain.Model.Aggregates;
using Veygo.Platform.Iam.Domain.Repositories;
using Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Veygo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Veygo.Platform.Iam.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     EF Core implementation of <see cref="IUserRepository" />.
/// </summary>
public class UserRepository(AppDbContext context) : BaseRepository<User>(context), IUserRepository
{
    public async Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await Context.Set<User>().FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public async Task<bool> ExistsByEmailAsync(string email, int? exceptUserId = null,
        CancellationToken cancellationToken = default) =>
        await Context.Set<User>().AnyAsync(user => user.Email == email &&
                                                   (!exceptUserId.HasValue || user.Id != exceptUserId.Value),
            cancellationToken);
}
