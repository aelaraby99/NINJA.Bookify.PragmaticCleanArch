using NINJA.Bookify.Domain.Abstractions;

namespace NINJA.Bookify.Domain.Entities.Bookings.Events;

public sealed record BookingCompletedDomainEvent(Guid id): IDomainEvent;