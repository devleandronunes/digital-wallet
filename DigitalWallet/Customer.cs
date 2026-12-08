namespace DigitalWallet;

public sealed record Customer
{
    public string Name { get; }
    public string Email { get; }
    public Cpf Cpf { get; }

    public Customer(string name, string email, Cpf cpf)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (!HasEmailFormat(email)) throw new ArgumentException("Invalid email.", nameof(email));

        Name = name;
        Email = email;
        Cpf = cpf;
    }

    public bool Equals(Customer? other) => other is not null && Cpf == other.Cpf;
    public override int GetHashCode() => Cpf.GetHashCode();

    private static bool HasEmailFormat(string email)
    {
        string[] parts = email.Split('@');
        if (parts.Length != 2 || email.Contains(' ')) return false;

        string local = parts[0];
        string domain = parts[1];
        return local.Length > 0
            && domain.Contains('.')
            && !domain.StartsWith('.')
            && !domain.EndsWith('.');
    }
}
