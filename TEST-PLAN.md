# Test plan - digital-wallet

Roteiro manual do programa de console. Os valores são em reais; centavos com vírgula (`1234,50`), sem separador de milhar. Datas em `dd/MM/yyyy`.

Como executar: `dotnet run --project DigitalWallet`. Menu: `1` abrir conta, `2` depósito, `3` saque, `4` transferência, `5` extrato, `6` boleto, `0` sair.

Execução de 2026-12-12, com as entradas enviadas ao programa por pipe. Testes automatizados na mesma data: `dotnet test`, 102 de 102 verdes.

CPFs fictícios usados: Ana `111.444.777-35`, Bia `123.456.789-09`.

## Roteiro

| Caso | Opção | Entrada | Esperado | Obtido | OK |
|---|---|---|---|---|---|
| a. Abrir conta (com máscara) | 1 | Ana, `ana@email.com`, `111.444.777-35` | conta aberta | "Account opened." | sim |
| a. Abrir segunda conta | 1 | Bia, `bia@email.com`, `12345678909` | conta aberta | "Account opened." | sim |
| a. CPF com dígito verificador errado | 1 | `11144477734` | recusa | "Refused: Invalid CPF number." | sim |
| a. CPF de dígitos repetidos | 1 | `11111111111` | recusa | "Refused: Invalid CPF number." | sim |
| a. CPF curto | 1 | `123` | recusa | "Refused: Invalid CPF number." | sim |
| a. CPF que já tem conta | 1 | `11144477735` | recusa | "Refused: This CPF already has an account." | sim |
| a. Nome vazio | 1 | (vazio) | recusa | "Refused: The value cannot be an empty string or composed entirely of whitespace." | sim |
| a. E-mail sem arroba | 1 | `sem-arroba` | recusa | "Refused: Invalid email." | sim |
| b. Depósito | 2 | Ana; `100,00` | saldo 100,00 | "Balance: 100,00" | sim |
| b. Saque | 3 | Ana; `30,50` | saldo 69,50 | "Balance: 69,50" | sim |
| b. Saque maior que o saldo | 3 | Ana; `100` | recusa; saldo continua 69,50 | "Refused: Not enough balance."; extrato com 2 lançamentos e "Balance: 69,50" | sim |
| b. Saque do saldo exato | 3 | Ana; `69,50` | saldo 0,00 | "Balance: 0,00" | sim |
| b. Saque de zero | 3 | Ana; `0` | recusa | "Refused: the amount must be greater than zero." | sim |
| b. Valor em texto | 2 | Ana; `abc` | recusa | "That is not a valid amount." | sim |
| b. Valor com ponto | 2 | Ana; `5.25` | recusa | "That is not a valid amount." | sim |
| b. Valor negativo | 2 | Ana; `-5` | recusa | "That is not a valid amount." | sim |
| b. CPF sem conta | 2 | `99999999999` (CPF inválido) | recusa | "Refused: Invalid CPF number." | sim |
| b. CPF válido sem conta | 5 | `12345678909` (conta não aberta na sessão) | avisa | "No account for this CPF." | sim |
| c. Transferência | 4 | Ana para Bia; `30` (Ana 100, Bia 50) | Ana 70,00; Bia 80,00 | "Transfer done."; extratos com "Balance: 70,00" e "Balance: 80,00" | sim |
| c. Extrato da origem | 5 | Ana | depósito 100,00 e saque 30,00 | os dois lançamentos, "Balance: 70,00" | sim |
| c. Extrato do destino | 5 | Bia | depósito 50,00 e depósito 30,00 | os dois lançamentos, "Balance: 80,00" | sim |
| c. Saldo exato | 4 | Ana para Bia; `70` | Ana 0,00; Bia 150,00 | "Transfer done."; "Balance: 0,00" e "Balance: 150,00" | sim |
| d. Saldo insuficiente | 4 | Ana para Bia; `70,01` (Ana 70) | recusa; saldos iguais | "Refused: Not enough balance."; extratos sem lançamento novo | sim |
| d. Mesma conta | 4 | Ana para Ana; `10` | recusa | "Refused: Origin and destination are the same." | sim |
| d. Destino sem conta | 4 | Ana para `98765432100`; `10` | recusa | "Refused: Unknown destination." | sim |
| d. Origem sem conta | 4 | `98765432100` para Ana; `10` | recusa | "Refused: Unknown origin." | sim |
| d. Valor zero | 4 | Ana para Bia; `0` | recusa | "Refused: the amount must be greater than zero." | sim |
| e. Boleto vencido há 10 dias | 6 | `200,00`; vencimento 02/12/2026 | vencido; 200 + 2% (4,00) + 1% ao mês por 10 dias (0,67) | "Overdue."; "Amount due today: 204,67" | sim |
| e. Boleto que vence hoje | 6 | `200,00`; 12/12/2026 | em dia; sem acréscimo | "Not overdue."; "Amount due today: 200,00" | sim |
| e. Boleto a vencer | 6 | `200,00`; 17/12/2026 | em dia; sem acréscimo | "Not overdue."; "Amount due today: 200,00" | sim |
| e. Boleto de valor zero | 6 | `0` | recusa | "Refused: the amount must be greater than zero." | sim |
| e. Data em outro formato | 6 | `200,00`; `2026-12-10` | recusa | "Invalid date." | sim |
| e. Data inexistente | 6 | `200,00`; `31/02/2026` | recusa | "Invalid date." | sim |

## Defeito encontrado e corrigido

Na primeira execução, a transferência para um destino sem conta mostrava "Unknown origin." e a de uma origem sem conta mostrava "Unknown destination.": as duas mensagens estavam trocadas em `Bank.Transfer`. Nenhum teste automatizado conferia a mensagem. Os testes `Transfer_UnknownOrigin_...` e `Transfer_UnknownDestination_...` passaram a conferir o parâmetro e a mensagem; os dois falharam antes da correção, e os 102 passam depois. Os dois casos foram repetidos e agora mostram a mensagem certa.

## Regra de leitura dos números

- A leitura usa a cultura `pt-BR` com `NumberStyles.AllowDecimalPoint`: só a vírgula é separador decimal e não há separador de milhar nem sinal.
- `5,25` vale 5,25. `5.25`, `1.000`, `1.000,50` e `-5` são recusados em vez de adivinhados.
- O resultado é exibido em `pt-BR`, com duas casas.

## O que não é coberto por teste automatizado

O menu e a exibição ficam no `Program.cs`. A leitura de valores e datas está em `InputParser`, que tem testes. O roteiro acima confere o menu de ponta a ponta.
