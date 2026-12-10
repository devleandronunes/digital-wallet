namespace DigitalWallet;

public enum TransactionType
{
    Deposit,
    Withdrawal
}

public sealed record Transaction(TransactionType Type, Money Amount, DateOnly Date);
