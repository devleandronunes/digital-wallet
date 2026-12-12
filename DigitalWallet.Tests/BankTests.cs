namespace DigitalWallet.Tests;

public class BankTests
{
    private static readonly DateOnly Day = new(2027, 1, 10);
    private static readonly Cpf AnaCpf = new("11144477735");
    private static readonly Cpf BiaCpf = new("12345678909");

    private static Customer CreateCustomer(string name = "Ana Souza", string cpf = "11144477735") =>
        new(name, "ana@example.com", new Cpf(cpf));

    [Fact]
    public void OpenAccount_ReturnsEmptyAccountOfTheCustomer()
    {
        var bank = new Bank();
        var customer = CreateCustomer();

        var account = bank.OpenAccount(customer);

        Assert.Equal(customer, account.Owner);
        Assert.Equal(new Money(0m), account.Balance);
    }

    [Fact]
    public void OpenAccount_SameCpfTwice_Throws()
    {
        var bank = new Bank();
        bank.OpenAccount(CreateCustomer());

        Assert.Throws<InvalidOperationException>(() => bank.OpenAccount(CreateCustomer(name: "Ana S. Lima")));
    }

    [Fact]
    public void FindByCpf_Existing_ReturnsTheSameAccount()
    {
        var bank = new Bank();
        var ana = bank.OpenAccount(CreateCustomer());
        var bia = bank.OpenAccount(CreateCustomer(name: "Bia Lima", cpf: "12345678909"));

        Assert.Same(ana, bank.FindByCpf(new Cpf("111.444.777-35")));
        Assert.Same(bia, bank.FindByCpf(new Cpf("12345678909")));
    }

    [Fact]
    public void FindByCpf_Unknown_ReturnsNull() =>
        Assert.Null(new Bank().FindByCpf(new Cpf("98765432100")));

    private static (Bank Bank, Account Ana, Account Bia) CreateBankWithTwoAccounts()
    {
        var bank = new Bank();
        var ana = bank.OpenAccount(CreateCustomer());
        var bia = bank.OpenAccount(CreateCustomer(name: "Bia Lima", cpf: "12345678909"));
        ana.Deposit(new Money(100m), Day);
        bia.Deposit(new Money(50m), Day);
        return (bank, ana, bia);
    }

    private static void AssertNothingChanged(Account ana, Account bia)
    {
        Assert.Equal(new Money(100m), ana.Balance);
        Assert.Single(ana.Transactions);
        Assert.Equal(new Money(50m), bia.Balance);
        Assert.Single(bia.Transactions);
    }

    [Fact]
    public void Transfer_Accepted_MovesMoneyAndKeepsTotal()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();
        var totalBefore = ana.Balance.Amount + bia.Balance.Amount;

        bank.Transfer(AnaCpf, BiaCpf, new Money(30m), Day);

        Assert.Equal(new Money(70m), ana.Balance);
        Assert.Equal(new Money(80m), bia.Balance);
        Assert.Equal(totalBefore, ana.Balance.Amount + bia.Balance.Amount);
        Assert.Equal(new Transaction(TransactionType.Withdrawal, new Money(30m), Day), ana.Transactions[1]);
        Assert.Equal(new Transaction(TransactionType.Deposit, new Money(30m), Day), bia.Transactions[1]);
        Assert.Equal(2, ana.Transactions.Count);
        Assert.Equal(2, bia.Transactions.Count);
    }

    [Fact]
    public void Transfer_ExactBalance_IsAccepted()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        bank.Transfer(AnaCpf, BiaCpf, new Money(100m), Day);

        Assert.Equal(new Money(0m), ana.Balance);
        Assert.Equal(new Money(150m), bia.Balance);
    }

    [Fact]
    public void Transfer_UnknownOrigin_Throws_AndChangesNothing()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        var ex = Assert.Throws<ArgumentException>(() => bank.Transfer(new Cpf("98765432100"), BiaCpf, new Money(10m), Day));

        Assert.Equal("fromCpf", ex.ParamName);
        Assert.Contains("origin", ex.Message);

        AssertNothingChanged(ana, bia);
    }

    [Fact]
    public void Transfer_UnknownDestination_Throws_AndChangesNothing()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        var ex = Assert.Throws<ArgumentException>(() => bank.Transfer(AnaCpf, new Cpf("98765432100"), new Money(10m), Day));

        Assert.Equal("toCpf", ex.ParamName);
        Assert.Contains("destination", ex.Message);

        AssertNothingChanged(ana, bia);
    }

    [Fact]
    public void Transfer_SameAccount_Throws_AndChangesNothing()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        Assert.Throws<InvalidOperationException>(() => bank.Transfer(AnaCpf, AnaCpf, new Money(10m), Day));

        AssertNothingChanged(ana, bia);
    }

    [Fact]
    public void Transfer_ZeroAmount_Throws_AndChangesNothing()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        Assert.Throws<ArgumentOutOfRangeException>(() => bank.Transfer(AnaCpf, BiaCpf, new Money(0m), Day));

        AssertNothingChanged(ana, bia);
    }

    [Fact]
    public void Transfer_InsufficientBalance_Throws_AndChangesNothing()
    {
        var (bank, ana, bia) = CreateBankWithTwoAccounts();

        Assert.Throws<InvalidOperationException>(() => bank.Transfer(AnaCpf, BiaCpf, new Money(100.01m), Day));

        AssertNothingChanged(ana, bia);
    }
}
