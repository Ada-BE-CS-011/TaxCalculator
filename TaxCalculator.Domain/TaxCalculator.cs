using TaxCalculator.Domain.Services;

namespace TaxCalculator.Domain
{
    public class TaxCalculator
    {
        private readonly IRateProvider rateProvider;

        public TaxCalculator(IRateProvider rateProvider)
        {
            this.rateProvider = rateProvider;
        }

        public decimal CalculateTax(decimal income)
        {
            var rate = rateProvider.GetTaxRate(income);
            var tax = income * rate;

            return tax;
        }
    }
}
