using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Console;
using TaxCalculator.Console.Configuration;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        services.AddTaxCalculatorServices();

        var serviceProvider = services.BuildServiceProvider();
        serviceProvider.SeedDatabase();

        var app = serviceProvider.GetRequiredService<Application>();
        await app.RunAsync();
    }
}