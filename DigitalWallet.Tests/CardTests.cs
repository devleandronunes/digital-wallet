namespace DigitalWallet.Tests;

public class CardTests
{
    private readonly IPaymentMethod method = new Card();

    [Theory]
    [InlineData(100, 3.99)]
    [InlineData(200, 7.98)]
    [InlineData(10, 0.40)]
    public void FeeFor_Amount_IsPercentage(int amount, double fee) =>
        Assert.Equal(new Money((decimal)fee), method.FeeFor(new Money(amount)));

    [Fact]
    public void SettlementDate_IsThirtyCalendarDaysLater() =>
        Assert.Equal(new DateOnly(2027, 1, 30), method.SettlementDate(new DateOnly(2026, 12, 31)));

    [Fact]
    public void Accepts_AmountAtTheLimit_IsFalse() =>
        Assert.False(method.Accepts(new Money(0m)));

    [Fact]
    public void Accepts_AmountAboveTheLimit_IsTrue() =>
        Assert.True(method.Accepts(new Money(0.01m)));

    [Fact]
    public void FeeFor_ZeroAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => method.FeeFor(new Money(0m)));
}
