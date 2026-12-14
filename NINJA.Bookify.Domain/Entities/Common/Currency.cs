namespace NINJA.Bookify.Domain.Entities.Common;

public record Currency
{
    public string Code { get; init; }
    private Currency(string code)
    {
        Code = code;
    }
    internal static Currency None => new("");
    public static Currency USD => new("USD");
    public static Currency EUR => new("EUR");
    public static Currency EGP => new("EGP");

    public static Currency FromCode(string code)
    {
        return AllCurrencies.FirstOrDefault(c => c.Code == code) ?? throw new ArgumentException($"Invalid currency code: {code}");
    }

    public static readonly IReadOnlyList<Currency> AllCurrencies = new List<Currency>
    {
        USD,
        EUR,
        EGP
    };
}