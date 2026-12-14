using NINJA.Bookify.Domain.Abstractions;

namespace NINJA.Bookify.Domain.Entities.Users;

public interface IUserRepository : IUnitOfWork
{
    Task<User?> GetByIdAsync(Guid id,CancellationToken cancellationToken = default);
    void Add(User user);
}