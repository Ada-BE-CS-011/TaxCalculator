using TaxCalculator.Console.Models;

namespace TaxCalculator.Console.Services;

public class TaxCalculationService : ITaxCalculationService
{
    private readonly Domain.TaxCalculator _domainTaxCalculator;

    public TaxCalculationService(Domain.TaxCalculator domainTaxCalculator)
    {
        _domainTaxCalculator = domainTaxCalculator;
    }

    public Task<TaxCalculationResult> CalculateTaxAsync(decimal income)
    {
        var taxAmount = _domainTaxCalculator.CalculateTax(income);
        var taxRate = income > 0 ? taxAmount / income : 0;

        var result = new TaxCalculationResult(
            Income: income,
            TaxRate: taxRate,
            TaxAmount: taxAmount,
            NetIncome: income - taxAmount
        );

        return Task.FromResult(result);
    }

    public async Task<IEnumerable<TaxCalculationResult>> CalculateTaxesAsync(IEnumerable<decimal> incomes)
    {
        var results = new List<TaxCalculationResult>();

        foreach (var income in incomes)
        {
            var result = await CalculateTaxAsync(income);
            results.Add(result);
        }

        return results;
    }
}
