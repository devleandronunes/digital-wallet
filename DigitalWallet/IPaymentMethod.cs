namespace DigitalWallet;

public interface IPaymentMethod
{
    Money FeeFor(Money amount);
    DateOnly SettlementDate(DateOnly date);
    bool Accepts(Money amount);
}