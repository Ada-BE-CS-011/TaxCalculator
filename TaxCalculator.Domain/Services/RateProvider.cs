using TaxCalculator.Domain.Repositories;

namespace TaxCalculator.Domain.Services
{
    public class RateProvider : IRateProvider
    {
        private readonly IThresholdRepository thresholdRepository;

        public RateProvider(IThresholdRepository thresholdRepository)
        {
            this.thresholdRepository = thresholdRepository;
        }

        public decimal GetTaxRate(decimal income)
        {
            var threshold = thresholdRepository.GetLatestThreshold();
            if (income > threshold)
            {
                return 0.4m;
            }
            else
            {
                return 0.2m;
            }
        }
    }
}
