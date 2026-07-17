using Microsoft.EntityFrameworkCore;

namespace GreenFinanceSolutions.Data;

public class JournalContext : DbContext
{
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Entry> Entries { get; set; }
    public DbSet<Account> Accounts { get; set; }
    
    public JournalContext(DbContextOptions<JournalContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .Property(t => t.CreatedAt)
            .HasDefaultValueSql("NOW()"); 

        modelBuilder.Entity<Account>()
            .Property(a => a.CreatedAt)
            .HasDefaultValueSql("NOW()");
        
        modelBuilder.Entity<Entry>()
            .Property(entry => entry.Amount)
            .HasColumnType("bigint");
        
        modelBuilder.Entity<Account>()
            .Property(account => account.Type)
            .HasConversion<string>();
        
        // Seeding Accounts
        modelBuilder.Entity<Account>().HasData(
            new Account
            {
                Id = Guid.Parse("3b3e19e2-fce9-47c7-8d67-3f6eadaa838d"),
                Name = "bank:incoming",
                Type = AccountType.Assets
            },
            new Account
            {
                Id = Guid.Parse("3b3e19e2-fce9-47c7-8d67-3f6eadaa838a"),
                Name = "escrow:pending_settlement",
                Type = AccountType.Liabilities
            },
            new Account
            {
                Id = Guid.Parse("3b3e19e2-fce9-47c7-8d67-3f6eadaa838f"),
                Name = "seller:123:balance",
                Type = AccountType.Liabilities
            }
        );
        
    }
}

public class Transaction
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;

    public List<Entry> Entries { get; set; } = [];
    
    public DateTime TransactionDate { get; set; } // When this actually occurred
    public DateTime CreatedAt { get; private set; }  // When created in the DB
}

public class Entry
{
    public Guid Id { get; set; }
    public long Amount { get; set; }
    
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;
}

public class Account
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public AccountType Type { get; set; }
    
    public DateTime CreatedAt { get; private set; }  // When created in the DB
}

public enum AccountType
{
    Dividends,
    Expenses,
    Assets,
    Liabilities,
    Equity,
    Revenue
}