namespace TaxCalculator.Domain.Services
{
    public interface IRateProvider
    {
        decimal GetTaxRate(decimal income);
    }
}