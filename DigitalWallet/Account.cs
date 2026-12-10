namespace DigitalWallet;

public class Account
{
    public Customer Owner { get; }

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();
    public Money Balance => new(_transactions.Sum(t => t.Type == TransactionType.Deposit ? t.Amount.Amount : -t.Amount.Amount));

    public Account(Customer owner)
    {
        Owner = owner;
    }

    public void Deposit(Money amount, DateOnly date)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);
        _transactions.Add(new Transaction(TransactionType.Deposit, amount, date));
    }

    public void Withdraw(Money amount, DateOnly date)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);
        if (amount.Amount > Balance.Amount) throw new InvalidOperationException("Not enough balance.");
        _transactions.Add(new Transaction(TransactionType.Withdrawal, amount, date));
    }
}