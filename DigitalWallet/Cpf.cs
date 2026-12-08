namespace DigitalWallet;

public sealed record Cpf
{
    public string Number { get; }

    public Cpf(string number)
    {
        string digits = number.Replace(".", "").Replace("-", "");
        if (!IsValid(digits)) throw new ArgumentException("Invalid CPF number.", nameof(number));
        Number = digits;
    }

    private static bool IsValid(string n)
    {
        if (n.Length != 11 || !n.All(char.IsAsciiDigit)) return false;
        if (n.Distinct().Count() == 1) return false;
        return CheckDigit(n, 9) == n[9] - '0' && CheckDigit(n, 10) == n[10] - '0';
    }

    private static int CheckDigit(string n, int count)
    {
        int sum = 0;
        for (int i = 0; i < count; i++)
            sum += (n[i] - '0') * (count + 1 - i);
        int rest = sum % 11;
        return rest < 2 ? 0 : 11 - rest;
    }
}