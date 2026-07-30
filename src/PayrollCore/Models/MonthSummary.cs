namespace PayrollCore.Models;

public sealed class MonthSummary
{
    public required string Month { get; init; }
    public decimal Total { get; init; }
}
