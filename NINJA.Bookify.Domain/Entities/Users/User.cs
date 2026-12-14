using NINJA.Bookify.Domain.Entities.Users.Events;
namespace NINJA.Bookify.Domain.Entities.Users;

public class User: Entity<Guid>
{
    // Create is the Static Factory Method that creates a new instance of the User class with a unique identifier (Guid) and the provided first name, last name, and email. It encapsulates the creation logic and ensures that the User object is always created in a valid state.
    public static User Create(FirstName firstName,LastName lastName,Email email)
    {
        var user = new User(Guid.NewGuid(),firstName,lastName,email);
        user.RaiseDomainEvent(new UserCreatedDomainEvent(user.Id));
        return user;
    }
    private User(
        Guid id,
        FirstName firstName,
        LastName lastName,
        Email email
        ) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
    public FirstName FirstName { get; private set; }
    public LastName LastName { get; private set; }
    public Email Email { get; private set; }
}