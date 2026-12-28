using MegaStore.Domain.Identity.Entities;
using MegaStore.Domain.Identity.IRepository;
namespace MegaStore.Infrastructure.Identity;

public sealed class UserRepository : IUserRepository
{
    private readonly IdentityDbContext dbContext;

    public UserRepository(IdentityDbContext context)
    {
        dbContext = context;
    }
    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        
    }
}