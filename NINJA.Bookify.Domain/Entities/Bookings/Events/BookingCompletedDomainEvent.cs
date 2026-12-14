namespace NINJA.Bookify.Domain.Entities.Bookings.Events;

public sealed record BookingCompletedDomainEvent(Guid id): IDomainEvent;