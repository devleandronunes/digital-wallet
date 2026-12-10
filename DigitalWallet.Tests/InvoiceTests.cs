namespace DigitalWallet.Tests;

public class InvoiceTests
{
    private static readonly DateOnly Due = new(2027, 1, 10);

    [Fact]
    public void Ctor_Valid_KeepsData()
    {
        var invoice = new Invoice(new Money(300m), Due);

        Assert.Equal(new Money(300m), invoice.Amount);
        Assert.Equal(Due, invoice.DueDate);
    }

    [Fact]
    public void Ctor_ZeroAmount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Invoice(new Money(0m), Due));

    public static TheoryData<DateOnly, bool> OverdueCases => new()
    {
        { Due.AddDays(-1), false },
        { Due, false },
        { Due.AddDays(1), true }
    };

    [Theory]
    [MemberData(nameof(OverdueCases))]
    public void IsOverdue_ByDate(DateOnly today, bool expected) =>
        Assert.Equal(expected, new Invoice(new Money(300m), Due).IsOverdue(today));

    public static TheoryData<decimal, int, decimal> AmountDueCases => new()
    {
        { 300m, -1, 300.00m },
        { 300m, 0, 300.00m },
        { 300m, 1, 306.10m },
        { 300m, 10, 307.00m },
        { 300m, 30, 309.00m },
        { 100.08m, 10, 102.42m }
    };

    [Theory]
    [MemberData(nameof(AmountDueCases))]
    public void AmountDue_ByDaysLate(decimal amount, int daysAfterDue, decimal expected)
    {
        var invoice = new Invoice(new Money(amount), Due);

        Assert.Equal(new Money(expected), invoice.AmountDue(Due.AddDays(daysAfterDue)));
    }

    [Fact]
    public void AmountDue_RoundsOnlyTheTotal()
    {
        var invoice = new Invoice(new Money(100.08m), Due);

        Assert.NotEqual(new Money(100.08m + 2.00m + 0.33m), invoice.AmountDue(Due.AddDays(10)));
        Assert.Equal(new Money(102.42m), invoice.AmountDue(Due.AddDays(10)));
    }
}
