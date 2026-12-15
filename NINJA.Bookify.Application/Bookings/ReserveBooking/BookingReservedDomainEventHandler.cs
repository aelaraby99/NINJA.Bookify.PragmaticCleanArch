using NINJA.Bookify.Application.Abstractions.Email;
using NINJA.Bookify.Domain.Entities.Bookings;
using NINJA.Bookify.Domain.Entities.Bookings.Events;
using NINJA.Bookify.Domain.Entities.Users;

namespace NINJA.Bookify.Application.Bookings.ReserveBooking;

internal sealed class BookingReservedDomainEventHandler: INotificationHandler<BookingReservedDomainEvent>
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;

    public BookingReservedDomainEventHandler(IBookingRepository bookingRepository,IEmailService emailService,IUserRepository userRepository)
    {
        _bookingRepository = bookingRepository;
        _emailService = emailService;
        _userRepository = userRepository;
    }

    public async Task Handle(BookingReservedDomainEvent notification,CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetByIdAsync(notification.BookingId,cancellationToken);
        if (booking is null)
            return;
        var user = await _userRepository.GetByIdAsync(booking.UserId,cancellationToken);
        if (user is null)
            return;

        await _emailService.SendAsync(user.Email,
             "Booking Reserved",
             $"Your booking for apartment {booking.ApartmentId} from {booking.Duration.Start:yyyy-MM-dd} to {booking.Duration.End:yyyy-MM-dd} has been confirmed.");
    }
}