namespace DigitalWallet.Tests;

public class CpfTests
{
    [Theory]
    [InlineData("12345678909")]
    [InlineData("98765432100")]
    [InlineData("11144477735")]
    public void Ctor_Valid_KeepsDigits(string number) =>
        Assert.Equal(number, new Cpf(number).Number);

    [Fact]
    public void Ctor_Masked_KeepsOnlyDigits() =>
        Assert.Equal("11144477735", new Cpf("111.444.777-35").Number);

    [Fact]
    public void Equal_MaskedAndUnmasked() =>
        Assert.Equal(new Cpf("11144477735"), new Cpf("111.444.777-35"));

    [Theory]
    [InlineData("11144477743")]    // só o 1º verificador errado
    [InlineData("11144477736")]    // só o 2º verificador errado
    [InlineData("1114447773")]     // 10 dígitos
    [InlineData("111444777350")]   // 12 dígitos
    [InlineData("111A444777-35")]  // letra não é máscara
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("11111111111")]
    [InlineData("000.000.000-00")]
    public void Ctor_Invalid_Throws(string number) =>
        Assert.Throws<ArgumentException>(() => new Cpf(number));
}
