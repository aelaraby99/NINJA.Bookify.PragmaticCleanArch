using NINJA.Bookify.Domain.Abstractions;
using NINJA.Bookify.Domain.Entities.Common;

namespace NINJA.Bookify.Domain.Entities.Apartments;

public sealed class Apartment: Entity<Guid>
{
    private Apartment(
        Guid id,
        Name name,
        Description description,
        Address address,
        Money price,
        Money cleaningFee,
        List<Amenity> amenities
    ) : base(id)
    {
        Name = name;
        Description = description;
        Address = address;
        Price = price;
        CleaningFee = cleaningFee;
        Amenities = amenities;
    }
    public static Apartment Create(
        Name name,
        Description description,
        Address address,
        Money price,
        Money cleaningFee,
        List<Amenity> amenities
    )
    {
        return new Apartment(Guid.NewGuid(),name,description,address,price,cleaningFee,amenities);
    }
    public Name Name { get; private set; }
    public Description Description { get; private set; }
    public Address Address { get; private set; }
    public Money Price { get; private set; }
    public Money CleaningFee { get; private set; }
    public DateTime? LastBookedOnUtc { get; internal set; }
    public List<Amenity> Amenities { get; private set; } = new();
}
