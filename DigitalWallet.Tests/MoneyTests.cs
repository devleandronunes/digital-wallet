namespace DigitalWallet.Tests;

public class MoneyTests
{
    public static TheoryData<decimal> Negative => new() { -0.01m, -1m };

    [Theory]
    [MemberData(nameof(Negative))]
    public void Ctor_Negative_Throws(decimal amount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Money(amount));

    [Fact]
    public void Ctor_Zero_IsAccepted() =>
        Assert.Equal(0m, new Money(0m).Amount);

    [Fact]
    public void Equal_SameValue()
    {
        Assert.Equal(new Money(2.5m), new Money(2.50m));
        Assert.Equal(new Money(2.5m).GetHashCode(), new Money(2.50m).GetHashCode());
    }

    [Fact]
    public void Add_DoesNotChangeOperands()
    {
        var a = new Money(1m); var b = new Money(2m);
        var total = a.Add(b);
        Assert.Equal(new Money(3m), total);
        Assert.Equal(new Money(1m), a);
        Assert.Equal(new Money(2m), b);
    }

    [Fact]
    public void Subtract_DoesNotChangeOperands()
    {
        var a = new Money(3m); var b = new Money(1m);
        var rest = a.Subtract(b);
        Assert.Equal(new Money(2m), rest);
        Assert.Equal(new Money(3m), a);
        Assert.Equal(new Money(1m), b);
    }

    [Fact]
    public void Subtract_MoreThanAvailable_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Money(1m).Subtract(new Money(1.01m)));

    public static TheoryData<decimal, decimal> RoundingCases => new()
    {
        { 1.125m, 1.12m },
        { 1.135m, 1.14m },
        { 1.145m, 1.14m },
        { 1.1251m, 1.13m }
    };

    [Theory]
    [MemberData(nameof(RoundingCases))]
    public void Ctor_MoreThanTwoPlaces_RoundsToEven(decimal amount, decimal expected) =>
        Assert.Equal(expected, new Money(amount).Amount);

    [Fact]
    public void Operators_CompareByValue()
    {
        Assert.True(new Money(1m) == new Money(1m));
        Assert.False(new Money(1m) != new Money(1m));
        Assert.True(new Money(1m) != new Money(2m));
        Assert.False(new Money(1m) == new Money(2m));
    }
}
