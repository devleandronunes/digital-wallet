namespace DigitalWallet.Tests;

public class PaymentMethodSelectorTests
{
    [Fact]
    public void Cheapest_ReturnsTheMethodWithLowestFee()
    {
        var pix = new Pix();

        var chosen = PaymentMethodSelector.Cheapest([new Boleto(), new Card(), pix], new Money(200m));

        Assert.Same(pix, chosen);
    }

    [Fact]
    public void Cheapest_IgnoresMethodThatDoesNotAcceptTheAmount()
    {
        var card = new Card();

        var chosen = PaymentMethodSelector.Cheapest([new Boleto(), card], new Money(2m));

        Assert.Same(card, chosen);
    }

    [Fact]
    public void Cheapest_NoMethodAcceptsTheAmount_Throws() =>
        Assert.Throws<InvalidOperationException>(() => PaymentMethodSelector.Cheapest([new Boleto()], new Money(2m)));

    [Fact]
    public void Cheapest_EmptyList_Throws() =>
        Assert.Throws<ArgumentException>(() => PaymentMethodSelector.Cheapest([], new Money(200m)));

    [Fact]
    public void Cheapest_SameFee_KeepsTheFirst()
    {
        var first = new Pix();

        var chosen = PaymentMethodSelector.Cheapest([first, new Pix()], new Money(200m));

        Assert.Same(first, chosen);
    }

    [Fact]
    public void Cheapest_NewPaymentMethod_WorksWithoutChangingTheSelector()
    {
        var crypto = new Crypto();

        var chosen = PaymentMethodSelector.Cheapest([new Boleto(), new Card(), crypto], new Money(200m));

        Assert.Same(crypto, chosen);
    }

    // Fourth method created only in the test project: it proves polymorphism.
    private class Crypto : IPaymentMethod
    {
        public Money FeeFor(Money amount) => new(1m);

        public DateOnly SettlementDate(DateOnly date) => date;

        public bool Accepts(Money amount) => true;
    }
}
