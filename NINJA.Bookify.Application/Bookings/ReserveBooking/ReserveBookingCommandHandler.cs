using NINJA.Bookify.Application.Abstractions.Messaging;
using NINJA.Bookify.Domain.Entities.Apartments;
using NINJA.Bookify.Domain.Entities.Bookings;
using NINJA.Bookify.Domain.Entities.Users;

namespace NINJA.Bookify.Application.Bookings.ReserveBooking;

internal sealed class ReserveBookingCommandHandler: ICommandHandler<ReserveBookingCommand,Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IBookingRepository _bookingRepository;
    private readonly IApartmentRepository _apartmentRepository;
    public Task<Result<Result<Guid>>> Handle(ReserveBookingCommand request,CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
