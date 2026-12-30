namespace DigitalWallet.Tests;

public class PixTests
{
    private readonly IPaymentMethod method = new Pix();

    [Fact]
    public void FeeFor_AnyAmount_IsZero() =>
        Assert.Equal(new Money(0m), method.FeeFor(new Money(200m)));

    [Fact]
    public void SettlementDate_IsSameDay() =>
        Assert.Equal(new DateOnly(2026, 12, 31), method.SettlementDate(new DateOnly(2026, 12, 31)));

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
