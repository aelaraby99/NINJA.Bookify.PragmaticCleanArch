namespace NINJA.Bookify.Domain.Entities.Apartments;

public interface IApartmentRepository : IUnitOfWork
{
    Task<Apartment?> GetByIdAsync(Guid id,CancellationToken cancellationToken = default);
}