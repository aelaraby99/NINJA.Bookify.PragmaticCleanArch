using NINJA.Bookify.Domain.Entities.Common;

namespace NINJA.Bookify.Domain.Entities.Bookings;

public record PricingDetails(
    Money PriceForPeriod,
    Money CleaningFee,
    Money AmenitiesUpCharge,
    Money TotalPrice
);