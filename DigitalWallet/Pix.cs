namespace DigitalWallet;

public class Pix : IPaymentMethod
{
    public Money FeeFor(Money amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount.Amount);
        return new Money(0m);
    }

    public DateOnly SettlementDate(DateOnly date) => date;

    public bool Accepts(Money amount) => amount.Amount > 0;
}