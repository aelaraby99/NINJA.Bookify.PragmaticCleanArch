namespace NINJA.Bookify.Domain.Entities.Users.Events;

public sealed record UserCreatedDomainEvent(Guid UserId): IDomainEvent;