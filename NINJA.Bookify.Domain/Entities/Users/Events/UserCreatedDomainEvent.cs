using NINJA.Bookify.Domain.Abstractions;
namespace NINJA.Bookify.Domain.Entities.Users.Events;

public sealed record UserCreatedDomainEvent(Guid UserId): IDomainEvent;