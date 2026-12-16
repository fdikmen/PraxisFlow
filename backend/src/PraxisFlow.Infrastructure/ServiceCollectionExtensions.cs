using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PraxisFlow.Application;

namespace PraxisFlow.Infrastructure;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    { var cs = config.GetConnectionString("Postgres") ?? "Host=localhost;Database=praxisflow"; services.AddDbContext<PraxisDbContext>(o => o.UseNpgsql(cs)); services.AddScoped<IPracticeDb>(sp => sp.GetRequiredService<PraxisDbContext>()); services.AddScoped<IPracticeService, PracticeService>(); services.AddScoped<IConversationService, ConversationService>(); services.AddScoped<IIntegrationService, IntegrationService>(); services.AddSingleton<ISecretProtector, AesGcmSecretProtector>(); services.AddSingleton<IIntegrationProvider, MockIntegrationProvider>(); services.AddSingleton<IIntegrationProvider, WebhookIntegrationProvider>(); services.AddSingleton<IIntegrationProviderResolver, IntegrationProviderResolver>(); services.AddHttpClient<OpenAICompatibleProvider>(client => client.Timeout = TimeSpan.FromSeconds(config.GetValue("AI:TimeoutSeconds", 30))); if (string.Equals(config["AI:Provider"], "OpenAICompatible", StringComparison.OrdinalIgnoreCase)) services.AddScoped<IAIProvider, OpenAICompatibleProvider>(); else services.AddScoped<IAIProvider, MockAIProvider>(); services.AddScoped<IAIAssistantService, AIAssistantService>(); return services; }
}
