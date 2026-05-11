using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Console.Services;
using TaxCalculator.Console.UI;

namespace TaxCalculator.Console;

public class Application
{
    private readonly IServiceProvider _serviceProvider;

    public Application(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task RunAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var calculationService = scope.ServiceProvider.GetRequiredService<ITaxCalculationService>();

        ConsoleOutput.DisplayHeader();

        var incomes = new[] { 30000m, 45000m, 60000m, 75000m, 100000m };
        var results = await calculationService.CalculateTaxesAsync(incomes);

        foreach (var result in results)
        {
            ConsoleOutput.DisplayTaxCalculation(result);
        }

        ConsoleOutput.DisplayFooter();
    }
}
