namespace NINJA.Bookify.Domain.Entities.Common;

public record Money(decimal Amount,Currency Currency)
{
    public static Money Create(decimal amount,string currencyCode)
    {
        var currency = Currency.FromCode(currencyCode);
        return new Money(amount,currency);
    }
    public static Money Zero() => new Money(0,Currency.None);
    public static Money operator +(Money first,Money second)
    {
        if (first.Currency != second.Currency)
            throw new InvalidOperationException("Cannot add money with different currencies.");
        return new Money(first.Amount + second.Amount,first.Currency);
    }
    public static Money operator -(Money first,Money second)
    {
        if (first.Currency != second.Currency)
            throw new InvalidOperationException("Cannot subtract money with different currencies.");
        return new Money(first.Amount - second.Amount,first.Currency);
    }
    public static Money operator *(Money money,decimal multiplier)
    {
        return new Money(money.Amount * multiplier,money.Currency);
    }
    public static Money operator /(Money money,decimal divisor)
    {
        return new Money(money.Amount / divisor,money.Currency);
    }
    public static Money Zero(Currency currency) => new Money(0,currency);
    public bool IsZero() => this == Zero(Currency);
}