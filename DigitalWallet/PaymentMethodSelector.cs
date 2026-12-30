namespace DigitalWallet;

public static class PaymentMethodSelector
{
    public static IPaymentMethod Cheapest(IReadOnlyList<IPaymentMethod> options, Money amount)
    {
        if (options.Count == 0)
            throw new ArgumentException("The payment method list is empty.", nameof(options));

        IPaymentMethod? best = null;
        foreach (var option in options)
        {
            if (!option.Accepts(amount))
                continue;

            if (best is null || option.FeeFor(amount).Amount < best.FeeFor(amount).Amount)
                best = option;
        }

        if (best is null)
            throw new InvalidOperationException("No payment method accepts this amount.");

        return best;
    }
}