namespace NINJA.Bookify.Domain.Entities.Users;

public static class UserErrors
{
    public static readonly Error NotFound = new("User.NotFound","User not found.");
}