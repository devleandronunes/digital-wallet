using System.Globalization;

namespace DigitalWallet;

public static class InputParser
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static bool TryParseMoney(string? text, out Money money)
    {
        money = default!;
        if (!decimal.TryParse(text?.Trim(), NumberStyles.AllowDecimalPoint, PtBr, out var value))
            return false;
        money = new Money(value);
        return true;
    }

    public static bool TryParseDate(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "dd/MM/yyyy", PtBr, DateTimeStyles.None, out date);
}
