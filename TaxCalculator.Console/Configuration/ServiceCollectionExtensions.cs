using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaxCalculator.Console.Services;
using TaxCalculator.Domain.Data;
using TaxCalculator.Domain.Repositories;
using TaxCalculator.Domain.Services;

namespace TaxCalculator.Console.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTaxCalculatorServices(this IServiceCollection services)
    {
        services.AddDbContext<TaxCalculatorDbContext>(options => options.UseInMemoryDatabase("TaxCalculatorDb"));
        services.AddScoped<ITaxCalculationService, TaxCalculationService>();
        services.AddScoped<IThresholdRepository, ThresholdRepository>();
        services.AddScoped<IRateProvider, RateProvider>();
        services.AddScoped<Domain.TaxCalculator>();
        services.AddScoped<Application>();

        return services;
    }
}
