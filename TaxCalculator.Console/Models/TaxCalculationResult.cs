namespace TaxCalculator.Console.Models;

public record TaxCalculationResult(
    decimal Income,
    decimal TaxRate,
    decimal TaxAmount,
    decimal NetIncome);
