namespace DigitalWallet;

public class Boleto : IPaymentMethod
{
    private const decimal Fee = 3.49m;
    private const int SettlementDays = 2;

    public Money FeeFor(Money amount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(amount.Amount, Fee);
        return new Money(Fee);
    }

    public DateOnly SettlementDate(DateOnly date) => date.AddDays(SettlementDays);

    public bool Accepts(Money amount) => amount.Amount > Fee;
}
