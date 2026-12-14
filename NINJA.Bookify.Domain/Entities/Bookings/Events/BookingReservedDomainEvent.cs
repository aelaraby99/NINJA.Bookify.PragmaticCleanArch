namespace NINJA.Bookify.Domain.Entities.Bookings.Events;

public sealed record BookingReservedDomainEvent(Guid BookingId): IDomainEvent;