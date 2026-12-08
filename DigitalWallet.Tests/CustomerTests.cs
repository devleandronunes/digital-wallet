namespace DigitalWallet.Tests;

public class CustomerTests
{
    private static Customer CreateCustomer(
        string name = "Ana Souza",
        string email = "ana@example.com",
        string cpf = "11144477735") => new(name, email, new Cpf(cpf));

    [Fact]
    public void Ctor_Valid_KeepsData()
    {
        var customer = CreateCustomer();

        Assert.Equal("Ana Souza", customer.Name);
        Assert.Equal("ana@example.com", customer.Email);
        Assert.Equal(new Cpf("11144477735"), customer.Cpf);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Ctor_BlankName_Throws(string name) =>
        Assert.Throws<ArgumentException>(() => CreateCustomer(name: name));

    [Theory]
    [InlineData("")]
    [InlineData("ana")]
    [InlineData("ana@")]
    [InlineData("@example.com")]
    [InlineData("ana@example")]
    [InlineData("ana@@example.com")]
    [InlineData("ana souza@example.com")]
    [InlineData("ana@.com")]
    [InlineData("ana@example.")]
    public void Ctor_InvalidEmail_Throws(string email) =>
        Assert.Throws<ArgumentException>(() => CreateCustomer(email: email));

    [Fact]
    public void Equal_SameCpf_IgnoresNameAndEmail()
    {
        var first = CreateCustomer();
        var second = CreateCustomer(name: "Ana S. Lima", email: "lima@example.com");

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void NotEqual_DifferentCpf() =>
        Assert.NotEqual(CreateCustomer(), CreateCustomer(cpf: "12345678909"));
}
