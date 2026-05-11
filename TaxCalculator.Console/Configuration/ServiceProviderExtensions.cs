using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Domain.Data;
using TaxCalculator.Domain.Entities;

namespace TaxCalculator.Console.Configuration;

public static class ServiceProviderExtensions
{
    public static void SeedDatabase(this ServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TaxCalculatorDbContext>();

        if (context.Thresholds.Any())
            return;

        var thresholds = new[]
        {
            new Threshold
            {
                Value = 50000m,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new Threshold
            {
                Value = 60000m,
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Thresholds.AddRange(thresholds);
        context.SaveChanges();
    }
}
