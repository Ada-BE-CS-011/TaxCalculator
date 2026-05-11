using TaxCalculator.Console.Models;

namespace TaxCalculator.Console.UI;

public static class ConsoleOutput
{
    public static void DisplayHeader()
    {
        System.Console.WriteLine("Tax Calculator Console Application");
        System.Console.WriteLine("==================================\n");
    }

    public static void DisplayTaxCalculation(TaxCalculationResult result)
    {
        System.Console.WriteLine($"Income: {result.Income:C}");
        System.Console.WriteLine($"Tax Rate: {result.TaxRate:P0}");
        System.Console.WriteLine($"Tax Amount: {result.TaxAmount:C}");
        System.Console.WriteLine($"Net Income: {result.NetIncome:C}");
        System.Console.WriteLine();
    }

    public static void DisplayFooter()
    {
        System.Console.WriteLine("\nPress any key to exit...");
        System.Console.ReadKey();
    }
}
