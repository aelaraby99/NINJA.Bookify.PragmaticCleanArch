namespace NINJA.Bookify.Domain.Abstractions;

public record Error(string Code,string Message)
{
    public static readonly Error None = new Error(string.Empty,string.Empty);
    public static readonly Error NullValue = new Error("NULL_VALUE","Value cannot be null");
}