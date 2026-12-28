using MegaStore.Domain.Identity.Entities;
namespace MegaStore.Domain.Identity.IRepository;

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken cancellationToken);
}