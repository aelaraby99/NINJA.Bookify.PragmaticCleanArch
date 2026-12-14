namespace NINJA.Bookify.Domain.Entities.Bookings.Events;

public sealed record BookingConfirmedDomainEvent(Guid id): IDomainEvent;