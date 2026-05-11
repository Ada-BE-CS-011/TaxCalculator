namespace TaxCalculator.Domain.Repositories
{
    public interface IThresholdRepository
    {
        decimal GetLatestThreshold();
    }
}