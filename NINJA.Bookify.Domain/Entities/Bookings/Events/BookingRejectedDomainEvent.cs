namespace NINJA.Bookify.Domain.Entities.Bookings.Events;

public sealed record BookingRejectedDomainEvent(Guid id): IDomainEvent;
