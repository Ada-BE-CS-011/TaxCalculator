using TaxCalculator.Console.Models;

namespace TaxCalculator.Console.Services;

public interface ITaxCalculationService
{
    Task<IEnumerable<TaxCalculationResult>> CalculateTaxesAsync(IEnumerable<decimal> incomes);
    Task<TaxCalculationResult> CalculateTaxAsync(decimal income);
}
