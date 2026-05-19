using System.Runtime.CompilerServices;

namespace GreenFinanceSolutions;

// Class is an object stored on the heap
// Struct is an object stored where you define it
public enum AccountType
{
    Dividend,
    Expense,
    Asset,
    Liability,
    Equity,
    Revenue
}

public enum CreditOrDebit
{
    Credit,
    Debit
}

struct Account(int id, string name, AccountType type)
{
    public int Id = id;
    public string Name = name;
    public AccountType Type = type;
}

struct ChartOfAccounts
{
    HashSet<Account> Accounts = new();

    public ChartOfAccounts()
    {
    }

    public void Add(Account account)
    {
        Accounts.Add(account);
    }

    public void Remove(Account account)
    {   
        Accounts.Remove(account);
    }

    public bool Has(int accountId)
    {
        return Accounts.Any(account => account.Id == accountId);
    }
}

struct JournalEntryLine(int id, int accountId, decimal amount, CreditOrDebit creditOrDebit)
{
    public int Id = id;
    public int AccountId = accountId;
    public decimal Amount = amount;
    public CreditOrDebit CreditOrDebit = creditOrDebit;
}

// Invariant: A transaction must affect 2 accounts
struct Transaction(int id, string description, List<JournalEntryLine> entries, DateTime date)
{
    public int Id = id;
    public string Description = description;
    public List<JournalEntryLine> Entries = entries;
    public DateTime Date = date;
}

struct Journal()
{
    public readonly List<Transaction> Transactions = [];

    public void Append(Transaction transaction)
    {
        var debits = transaction.Entries
            .Where(entry => entry.CreditOrDebit == CreditOrDebit.Debit)
            .Sum(entry => entry.Amount);
        
        var credits = transaction.Entries
            .Where(entry => entry.CreditOrDebit == CreditOrDebit.Credit)
            .Sum(entry => entry.Amount);

        if (credits != debits)
        {
            throw new ArgumentException("Transaction is unbalanced");
        }
        
        Transactions.Add(transaction);
    }
}

class Accounting
{
    public static bool IsBalanced(JournalEntryLine[] lines)
    {
        decimal total = 0;
        foreach (var line in lines)
        {
            total += line.Amount;
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        // var chartOfAccounts = new ChartOfAccounts();
        // var journal = new Journal();
        //
        // var cashAccount = new Account(1, "Cash", AccountType.Asset);
        // var ownerEquity = new Account(2, "Owner Equity", AccountType.Equity);
        //
        // chartOfAccounts.Add(cashAccount);
        // chartOfAccounts.Add(ownerEquity);
        //
        // var journalEntryLine = new JournalEntryLine(1, cashAccount.Id, 10_000, CreditOrDebit.Debit);
        // var journalEntryLine2 = new JournalEntryLine(2, ownerEquity.Id, 10_000, CreditOrDebit.Credit);
        //
        // var journalEntries = new List<JournalEntryLine>([journalEntryLine, journalEntryLine2]);
        //
        //
        // var initialInvestmentTransaction = new Transaction(
        //     1, "Mel invests $10,000 into the business", journalEntries, DateTime.Now
        // );
        //
        // if (!chartOfAccounts.Has(cashAccount.Id) || !chartOfAccounts.Has(ownerEquity.Id))
        // {
        //     throw new ArgumentException("Invalid Account Selected");
        // }
        //
        // journal.Append(initialInvestmentTransaction);
        //
        // foreach (var transaction in journal.Transactions)
        // {
        //     Console.WriteLine(transaction.Description);
        // }
    }
}