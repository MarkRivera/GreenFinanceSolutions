using GreenFinanceSolutions.Data;

namespace GreenFinanceSolutions.Domain;

public class Accounting
{
    public static bool IsBalanced(IReadOnlyList<JournalEntry> lines)
    {
        long total = 0;

        checked
        {
            foreach (var line in lines)
            {
                total += line.Amount;
            }
        }

        return total == 0;
    }

    public static bool HasMinimumEntries(IReadOnlyList<JournalEntry> lines)
    {
        return lines.Count >= 2;
    }

    public static bool IsValidTransaction(Transaction transaction)
    {
        var entries = transaction.JournalEntries;
        
        return HasMinimumEntries(entries) && IsBalanced(entries);
    }
}