using NINJA.Bookify.Application.Abstractions.Messaging;

namespace NINJA.Bookify.Application.Bookings.ReserveBooking;

public record ReserveBookingCommand(
    Guid ApartmentId,
    Guid UserId,
    DateOnly StartDate,
    DateOnly EndDate
): ICommand<Result<Guid>>;