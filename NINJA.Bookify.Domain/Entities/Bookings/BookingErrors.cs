using NINJA.Bookify.Domain.Abstractions;

namespace NINJA.Bookify.Domain.Entities.Bookings;

public static class BookingErrors
{
    public static Error NotFound = new Error("Booking.NotFound","The booking with the specified identifier was not found");

    public static Error Overlap = new Error("Bookinjg.Overlap","The current booking is overlaping with an exisiting one");

    public static Error NotReserved = new Error("Booking.NotReserved","The booking is not reserved");

    public static Error NotPending = new Error("Booking.NotPending","The booking is not pending");

    public static Error NotConfirmed = new Error("Booking.NotReserved","The booking is not confirmed");

    public static Error AlreadyStarted = new Error("Booking.AlreadyStarted","The booking has already started");
}