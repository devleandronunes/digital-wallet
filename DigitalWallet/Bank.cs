namespace DigitalWallet;

public class Bank
{
    private readonly List<Account> _accounts = new();

    public Account OpenAccount(Customer customer)
    {
        if (FindByCpf(customer.Cpf) is not null)
            throw new InvalidOperationException("This CPF already has an account.");

        var account = new Account(customer);
        _accounts.Add(account);
        return account;
    }

    public Account? FindByCpf(Cpf cpf)
    {
        foreach (var account in _accounts)
            if (account.Owner.Cpf == cpf) return account;
        return null;
    }

    public void Transfer(Cpf fromCpf, Cpf toCpf, Money amount, DateOnly date)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);
        var fromAccount = FindByCpf(fromCpf) ?? throw new ArgumentException("Unknown destination.", nameof(fromCpf));
        var toAccount = FindByCpf(toCpf) ?? throw new ArgumentException("Unknown origin.", nameof(toCpf));
        if (fromAccount == toAccount) throw new InvalidOperationException("Origin and destination are the same.");
        if (!fromAccount.CanWithdraw(amount)) throw new InvalidOperationException("Not enough balance.");
        fromAccount.Withdraw(amount, date);
        toAccount.Deposit(amount, date);
    }
}
