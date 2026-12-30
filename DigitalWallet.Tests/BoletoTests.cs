namespace DigitalWallet.Tests;

public class BoletoTests
{
    private readonly IPaymentMethod method = new Boleto();

    [Theory]
    [InlineData(10)]
    [InlineData(200)]
    public void FeeFor_AnyAmount_IsFixed(int amount) =>
        Assert.Equal(new Money(3.49m), method.FeeFor(new Money(amount)));

    [Fact]
    public void SettlementDate_IsTwoCalendarDaysLater() =>
        Assert.Equal(new DateOnly(2027, 1, 2), method.SettlementDate(new DateOnly(2026, 12, 31)));

    [Theory]
    [InlineData(2.00)]
    [InlineData(3.49)]
    public void FeeFor_AmountNotAboveFee_Throws(double amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => method.FeeFor(new Money((decimal)amount)));

    [Fact]
    public void FeeFor_AmountOneCentAboveFee_IsAccepted() =>
        Assert.Equal(new Money(3.49m), method.FeeFor(new Money(3.50m)));

    [Fact]
    public void Accepts_AmountAtTheLimit_IsFalse() =>
        Assert.False(method.Accepts(new Money(3.49m)));

    [Fact]
    public void Accepts_AmountAboveTheLimit_IsTrue() =>
        Assert.True(method.Accepts(new Money(3.50m)));

    [Fact]
    public void FeeFor_ZeroAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => method.FeeFor(new Money(0m)));
}
