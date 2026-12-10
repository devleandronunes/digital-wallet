namespace DigitalWallet;

public sealed class Invoice
{
    public Money Amount { get; }
    public DateOnly DueDate { get; }

    public Invoice(Money amount, DateOnly dueDate)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);

        Amount = amount;
        DueDate = dueDate;
    }

    public bool IsOverdue(DateOnly today) => today > DueDate;

    public Money AmountDue(DateOnly today)
    {
        if (!IsOverdue(today)) return Amount;
        int days = today.DayNumber - DueDate.DayNumber;
        decimal fine = Amount.Amount * 0.02m;
        decimal interest = Amount.Amount * 0.01m * days / 30m;
        return new Money(fine + interest + Amount.Amount);
    }
}
