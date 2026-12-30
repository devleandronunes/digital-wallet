namespace DigitalWallet;

public class Card : IPaymentMethod
{
    private const decimal FeeRate = 0.0399m;
    private const int SettlementDays = 30;

    public Money FeeFor(Money amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);
        return new Money(amount.Amount * FeeRate);
    }

    public DateOnly SettlementDate(DateOnly date) => date.AddDays(SettlementDays);

    public bool Accepts(Money amount) => amount.Amount > 0;
}
