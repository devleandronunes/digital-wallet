using Xunit;

namespace DigitalWallet.Tests;

public class InputParserTests
{
    public static TheoryData<string, decimal> ValidAmounts => new()
    {
        { "5,25", 5.25m },
        { "100", 100m },
        { "0", 0m },
        { "0,01", 0.01m },
        { "1000,50", 1000.50m },
        { " 12,3 ", 12.3m },
        { "10,005", 10.00m }
    };

    [Theory]
    [MemberData(nameof(ValidAmounts))]
    public void TryParseMoney_ValidText_ReturnsMoney(string text, decimal expected)
    {
        Assert.True(InputParser.TryParseMoney(text, out var money));
        Assert.Equal(new Money(expected), money);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("-5")]
    [InlineData("-5,00")]
    [InlineData("5.25")]
    [InlineData("1.000")]
    [InlineData("1.000,50")]
    [InlineData("5,2,5")]
    [InlineData("R$ 5,00")]
    [InlineData("1e3")]
    public void TryParseMoney_InvalidText_ReturnsFalse(string? text)
    {
        Assert.False(InputParser.TryParseMoney(text, out _));
    }

    [Fact]
    public void TryParseDate_ValidText_ReturnsDate()
    {
        Assert.True(InputParser.TryParseDate("10/01/2027", out var date));
        Assert.Equal(new DateOnly(2027, 1, 10), date);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2027-01-10")]
    [InlineData("31/02/2027")]
    [InlineData("10/13/2027")]
    [InlineData("1/1/2027")]
    [InlineData("abc")]
    public void TryParseDate_InvalidText_ReturnsFalse(string? text)
    {
        Assert.False(InputParser.TryParseDate(text, out _));
    }
}
