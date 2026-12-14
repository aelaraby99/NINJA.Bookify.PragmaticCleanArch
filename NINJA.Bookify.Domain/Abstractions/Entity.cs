using NINJA.Bookify.Domain.Abstractions;

namespace NINJA.Bookify.Domain.Abstractions;

public abstract class Entity<T>
{
    private readonly List<IDomainEvent> _domainEvents = new();
    protected Entity(T id)
    {
        Id = id;
    }
    public T Id { get; init; }

    public void ClearDomainEvents() => _domainEvents.Clear();
    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvents.AsReadOnly();
    public void RaiseDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}