using TaxCalculator.Domain.Data;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Domain.Repositories
{
    public class ThresholdRepository : IThresholdRepository
    {
        private readonly TaxCalculatorDbContext _context;

        public ThresholdRepository(TaxCalculatorDbContext context)
        {
            _context = context;
        }

        public decimal GetLatestThreshold()
        {
            var latestThreshold = _context.Thresholds
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefault();

            return latestThreshold?.Value ?? 0;
        }
    }
}
