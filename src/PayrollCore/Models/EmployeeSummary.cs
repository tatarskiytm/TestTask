namespace PayrollCore.Models;

public sealed class EmployeeSummary
{
    public required string Name { get; init; }
    public required string Surname { get; init; }
    public decimal Total { get; init; }
}
