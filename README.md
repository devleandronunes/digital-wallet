# digital-wallet

Carteira digital de console, em C# com testes em xUnit. Projeto de estudo de orientação a objetos: dinheiro com `decimal`, value objects, entidade com igualdade por identidade, ledger de lançamentos e transferência atômica em memória.

## O que faz

- Abre contas para clientes com CPF válido (dígitos verificadores conferidos; máscara aceita) e e-mail válido. Um CPF abre uma conta só.
- Deposita e saca. O saldo não é um campo: é calculado a partir dos lançamentos, que não podem ser alterados de fora.
- Transfere entre contas, ou muda os dois saldos, ou nenhum. Recusa valor zero, conta inexistente, mesma conta e saldo insuficiente antes de mexer em qualquer saldo.
- Calcula o valor de um boleto: vencido paga multa de 2% uma vez mais juros de 1% ao mês proporcional aos dias (mês de 30 dias), arredondado no total.
- Dinheiro tem 2 casas, com arredondamento `MidpointRounding.ToEven`.

## Como rodar

Requer o SDK do .NET 10. Na raiz do projeto:

```bash
dotnet run --project DigitalWallet
```

No menu: `1` abrir conta, `2` depósito, `3` saque, `4` transferência, `5` extrato, `6` boleto, `0` sair.

Valores usam vírgula para os centavos e **não aceitam separador de milhar** (`1234,50`; `5.25` e `1.000` são recusados). Datas em `dd/MM/yyyy`. Os dados vivem só na memória: ao sair, tudo se perde.

## Como testar

```bash
dotnet test
```

Os testes automatizados cobrem as regras de `Money`, `Cpf`, `Customer`, `Invoice`, `Account`, `Bank` e a leitura de valores e datas. O menu é conferido pelo roteiro manual em [TEST-PLAN.md](TEST-PLAN.md).

## O que não faz

- Não guarda dados: sem banco, arquivo ou histórico depois de fechar o programa.
- Não é seguro contra concorrência nem queda no meio de uma transferência; isso exige transação de banco.
- Não tem login, senha nem autorização.
- Não integra Pix, boleto real, banco ou antifraude; o boleto é só o cálculo do valor.
- Não aceita separador de milhar nos valores.
- Todos os CPFs e dados dos testes são fictícios.

## Estrutura

| Caminho | Conteúdo |
|---|---|
| `DigitalWallet/Money.cs` | valor monetário imutável, com 2 casas |
| `DigitalWallet/Cpf.cs` | CPF validado, igual por valor |
| `DigitalWallet/Customer.cs` | cliente, igual por CPF |
| `DigitalWallet/Invoice.cs` | boleto com multa e juros |
| `DigitalWallet/Transaction.cs` | lançamento (tipo, valor, data) |
| `DigitalWallet/Account.cs` | conta com ledger e saldo calculado |
| `DigitalWallet/Bank.cs` | contas por CPF e transferência atômica |
| `DigitalWallet/InputParser.cs` | leitura de valores e datas |
| `DigitalWallet/Program.cs` | menu, leitura e exibição |
| `DigitalWallet.Tests/` | testes xUnit |
