using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PraxisFlow.Application;

namespace PraxisFlow.Infrastructure;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    { var cs = config.GetConnectionString("Postgres") ?? "Host=localhost;Database=praxisflow;Username=postgres"; services.AddDbContext<PraxisDbContext>(o => o.UseNpgsql(cs)); services.AddScoped<IPracticeDb>(sp => sp.GetRequiredService<PraxisDbContext>()); services.AddScoped<IPracticeService, PracticeService>(); return services; }
}
