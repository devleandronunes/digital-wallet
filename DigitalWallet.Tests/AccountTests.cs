namespace DigitalWallet.Tests;

public class AccountTests
{
    private static readonly DateOnly Day = new(2027, 1, 10);

    private static Account CreateAccount() =>
        new(new Customer("Ana Souza", "ana@example.com", new Cpf("11144477735")));

    [Fact]
    public void NewAccount_HasZeroBalanceAndNoTransactions()
    {
        var account = CreateAccount();

        Assert.Equal(new Money(0m), account.Balance);
        Assert.Empty(account.Transactions);
    }

    [Fact]
    public void Deposit_RaisesBalanceAndRecordsTransaction()
    {
        var account = CreateAccount();

        account.Deposit(new Money(100m), Day);

        Assert.Equal(new Money(100m), account.Balance);
        Assert.Equal(new Transaction(TransactionType.Deposit, new Money(100m), Day), Assert.Single(account.Transactions));
    }

    [Fact]
    public void Withdraw_LowersBalanceAndRecordsTransaction()
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);

        account.Withdraw(new Money(30m), Day);

        Assert.Equal(new Money(70m), account.Balance);
        Assert.Equal(new Transaction(TransactionType.Withdrawal, new Money(30m), Day), account.Transactions[1]);
    }

    [Fact]
    public void Withdraw_ExactBalance_IsAccepted()
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);

        account.Withdraw(new Money(100m), Day);

        Assert.Equal(new Money(0m), account.Balance);
    }

    [Fact]
    public void Withdraw_MoreThanBalance_Throws_AndChangesNothing()
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);

        Assert.Throws<InvalidOperationException>(() => account.Withdraw(new Money(100.01m), Day));

        Assert.Equal(new Money(100m), account.Balance);
        Assert.Single(account.Transactions);
    }

    [Fact]
    public void Deposit_Zero_Throws_AndChangesNothing()
    {
        var account = CreateAccount();

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(new Money(0m), Day));

        Assert.Empty(account.Transactions);
    }

    [Fact]
    public void Withdraw_Zero_Throws_AndChangesNothing()
    {
        var account = CreateAccount();
        account.Deposit(new Money(50m), Day);

        Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(new Money(0m), Day));

        Assert.Single(account.Transactions);
    }

    [Fact]
    public void Balance_IsTheSumOfAllTransactions()
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);
        account.Withdraw(new Money(30.50m), Day);
        account.Deposit(new Money(10.25m), Day);
        account.Withdraw(new Money(5m), Day);

        Assert.Equal(new Money(74.75m), account.Balance);
        Assert.Equal(4, account.Transactions.Count);
    }

    [Fact]
    public void Transactions_CannotBeChangedFromOutside()
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);
        var forged = new Transaction(TransactionType.Deposit, new Money(999m), Day);

        var asList = (IList<Transaction>)account.Transactions;

        Assert.Throws<NotSupportedException>(() => asList.Add(forged));
        Assert.Throws<NotSupportedException>(() => asList[0] = forged);
        Assert.Throws<NotSupportedException>(() => asList.RemoveAt(0));
        Assert.Throws<InvalidCastException>(() => (List<Transaction>)account.Transactions);
        Assert.Equal(new Money(100m), account.Balance);
    }

    public static TheoryData<decimal, bool> CanWithdrawCases => new()
    {
        { 99.99m, true },
        { 100m, true },
        { 100.01m, false }
    };

    [Theory]
    [MemberData(nameof(CanWithdrawCases))]
    public void CanWithdraw_ComparesWithBalance(decimal amount, bool expected)
    {
        var account = CreateAccount();
        account.Deposit(new Money(100m), Day);

        Assert.Equal(expected, account.CanWithdraw(new Money(amount)));
    }
}
