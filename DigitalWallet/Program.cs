using System.Globalization;
using DigitalWallet;

var culture = CultureInfo.GetCultureInfo("pt-BR");
var bank = new Bank();
var running = true;

Console.WriteLine("Amounts use a comma for cents and no thousands separator (e.g. 1234,50). Dates are dd/MM/yyyy.");

while (running)
{
    Console.WriteLine();
    Console.WriteLine("1) Open account  2) Deposit  3) Withdraw  4) Transfer  5) Statement  6) Invoice  0) Exit");
    switch (Console.ReadLine())
    {
        case "1": Run(OpenAccount); break;
        case "2": Run(Deposit); break;
        case "3": Run(Withdraw); break;
        case "4": Run(Transfer); break;
        case "5": Run(Statement); break;
        case "6": Run(ShowInvoice); break;
        case "0":
        case null:
            running = false;
            break;
        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

void Run(Action action)
{
    try
    {
        action();
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("Refused: the amount must be greater than zero.");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"Refused: {ex.Message.Split(" (Parameter")[0]}");
    }
}

void OpenAccount()
{
    var name = ReadText("Name: ");
    var email = ReadText("Email: ");
    var cpf = new Cpf(ReadText("CPF: "));
    bank.OpenAccount(new Customer(name, email, cpf));
    Console.WriteLine("Account opened.");
}

void Deposit()
{
    var account = ReadAccount("CPF: ");
    if (account is null || !TryReadMoney("Amount: ", out var amount)) return;
    account.Deposit(amount, Today());
    ShowBalance(account);
}

void Withdraw()
{
    var account = ReadAccount("CPF: ");
    if (account is null || !TryReadMoney("Amount: ", out var amount)) return;
    account.Withdraw(amount, Today());
    ShowBalance(account);
}

void Transfer()
{
    var from = new Cpf(ReadText("From CPF: "));
    var to = new Cpf(ReadText("To CPF: "));
    if (!TryReadMoney("Amount: ", out var amount)) return;
    bank.Transfer(from, to, amount, Today());
    Console.WriteLine("Transfer done.");
}

void Statement()
{
    var account = ReadAccount("CPF: ");
    if (account is null) return;
    foreach (var t in account.Transactions)
        Console.WriteLine($"{t.Date:dd/MM/yyyy}  {t.Type,-10} {t.Amount.Amount.ToString("N2", culture),12}");
    ShowBalance(account);
}

void ShowInvoice()
{
    if (!TryReadMoney("Invoice amount: ", out var amount)) return;
    Console.Write("Due date (dd/MM/yyyy): ");
    if (!InputParser.TryParseDate(Console.ReadLine(), out var dueDate))
    {
        Console.WriteLine("Invalid date.");
        return;
    }
    var invoice = new Invoice(amount, dueDate);
    var today = Today();
    Console.WriteLine(invoice.IsOverdue(today) ? "Overdue." : "Not overdue.");
    Console.WriteLine($"Amount due today: {invoice.AmountDue(today).Amount.ToString("N2", culture)}");
}

Account? ReadAccount(string label)
{
    var account = bank.FindByCpf(new Cpf(ReadText(label)));
    if (account is null) Console.WriteLine("No account for this CPF.");
    return account;
}

void ShowBalance(Account account) =>
    Console.WriteLine($"Balance: {account.Balance.Amount.ToString("N2", culture)}");

string ReadText(string label)
{
    Console.Write(label);
    return Console.ReadLine() ?? "";
}

bool TryReadMoney(string label, out Money amount)
{
    Console.Write(label);
    if (InputParser.TryParseMoney(Console.ReadLine(), out amount)) return true;
    Console.WriteLine("That is not a valid amount.");
    return false;
}

DateOnly Today() => DateOnly.FromDateTime(DateTime.Today);
