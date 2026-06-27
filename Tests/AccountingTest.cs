using GreenFinanceSolutions.Data;
using GreenFinanceSolutions.Domain;
namespace Tests;

public class AccountingTest
{
    [Fact]
    public void TwoEntries_WhenSummedEqualZero_IsBalancedAndReturnsTrue()
    {
        var journalEntry1 = new JournalEntry { Amount = 500 };
        var journalEntry2 = new JournalEntry { Amount = -500 };
        
        var result = Accounting.IsBalanced([journalEntry1, journalEntry2]);
        Assert.True(result);
    }

    [Fact]
    public void TwoEntries_WhenSummedDoNotEqualZero_IsNotBalancedAndReturnsFalse()
    {
        var journalEntry1 = new JournalEntry { Amount = 500 };
        var journalEntry2 = new JournalEntry { Amount = -200 };
        
        var result = Accounting.IsBalanced([journalEntry1, journalEntry2]);
        Assert.False(result);
    }

    [Fact]
    public void ThreeEntries_WhenSummedEqualZero_IsBalancedAndReturnsTrue()
    {
        var journalEntry1 = new JournalEntry { Amount = 500 };
        var journalEntry2 = new JournalEntry { Amount = -200 };
        var journalEntry3 = new JournalEntry { Amount = -300 };
        
        var result = Accounting.IsBalanced([
            journalEntry1, journalEntry2, journalEntry3
        ]);
        Assert.True(result);
    }

    [Fact]
    public void ThreeEntries_WhenSummedDoNotEqualZero_IsNotBalancedAndReturnsFalse()
    {
        var journalEntry1 = new JournalEntry { Amount = 500 };
        var journalEntry2 = new JournalEntry { Amount = -200 };
        var journalEntry3 = new JournalEntry { Amount = -600 };

        var result = Accounting.IsBalanced([
            journalEntry1, journalEntry2, journalEntry3
        ]);
        
        Assert.False(result);
    }

    [Fact]
    public void ZeroEntries_IsBalancedAndReturnsTrue()
    {
        var result = Accounting.IsBalanced([]);
        Assert.True(result);
    }

    [Fact]
    public void ZeroEntries_WhenCheckedForMinimumNumberOfEntries_ReturnsFalse()
    {
        var result = Accounting.HasMinimumEntries([]);
        Assert.False(result);
    }

    [Fact]
    public void OneEntry_WhenCheckedForMinimumNumberOfEntries_ReturnsFalse()
    {
        var result = Accounting.HasMinimumEntries([new JournalEntry()]);
        Assert.False(result);
    }

    [Fact]
    public void TwoEntries_WhenCheckedForMinimumNumberOfEntries_ReturnsTrue()
    {
        var result = Accounting.HasMinimumEntries([new JournalEntry(), new JournalEntry()]);
        Assert.True(result);
    }

    [Fact]
    public void GreaterThanTwoEntries_WhenCheckedForMinimumNumberOfEntries_ReturnsTrue()
    {
        var result = Accounting.HasMinimumEntries([new JournalEntry(),  new JournalEntry(), new JournalEntry()]);
        Assert.True(result);
    }

    [Fact]
    public void EmptyTransaction_WhenValidated_ReturnsFalse()
    {
        var transaction = new Transaction();
        
        var result = Accounting.IsValidTransaction(transaction);
        
        Assert.False(result);
    }
    
    [Fact]
    public void UnbalancedTransaction_WhenValidated_ReturnsFalse()
    {
        var transaction = new Transaction
        {
            JournalEntries =
            [
                new JournalEntry { Amount = 500 },
                new JournalEntry { Amount = -250 }
            ]
        };
        
        var result = Accounting.IsValidTransaction(transaction);
        Assert.False(result);
    }
    
    [Fact]
    public void BalancedTransaction_WhenValidated_ReturnsTrue()
    {
        var transaction = new Transaction
        {
            JournalEntries =
            [
                new JournalEntry { Amount = 500 },
                new JournalEntry { Amount = -500 }
            ]
        };
        
        
        var result = Accounting.IsValidTransaction(transaction);
        Assert.True(result);
    }
}
