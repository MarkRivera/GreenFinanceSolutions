using GreenFinanceSolutions.Data;

namespace GreenFinanceSolutions.Domain;

public class Accounting
{
    public static bool IsBalanced(IReadOnlyList<Entry> lines)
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

    public static bool HasMinimumEntries(IReadOnlyList<Entry> lines)
    {
        return lines.Count >= 2;
    }

    public static bool IsValidTransaction(IReadOnlyList<Entry> entries)
    {
        return HasMinimumEntries(entries) && IsBalanced(entries);
    }
}