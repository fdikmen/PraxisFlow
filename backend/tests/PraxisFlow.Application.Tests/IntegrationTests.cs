using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PraxisFlow.Application;
using PraxisFlow.Infrastructure;

namespace PraxisFlow.Application.Tests;

public sealed class IntegrationTests
{
    [Fact]
    public async Task Integration_is_owner_scoped_and_mock_connection_is_recorded()
    {
        await using var db = await DatabaseAsync();
        var service = Service(db);
        var owner = $"integration-{Guid.NewGuid():N}@example.test";
        var integration = await service.CreateAsync(new CreateIntegrationCommand("Demo Kalender", "Mock", new Dictionary<string, string> { ["environment"] = "test" }), owner, CancellationToken.None);
        Assert.Empty((await service.ListAsync($"other-{owner}", CancellationToken.None)));
        Assert.Null(await service.GetAsync(integration.Id, "other@example.test", CancellationToken.None));

        var tested = await service.TestConnectionAsync(integration.Id, owner, CancellationToken.None);
        Assert.Equal("Connected", tested.Integration.Status);
        Assert.Contains(tested.Executions, execution => execution.Operation == "ConnectionTest" && execution.Status == "Completed");
        await service.DeleteAsync(integration.Id, owner, CancellationToken.None);
    }

    [Fact]
    public async Task Webhook_signature_and_duplicate_event_are_handled_safely()
    {
        await using var db = await DatabaseAsync();
        var service = Service(db);
        var owner = $"webhook-{Guid.NewGuid():N}@example.test";
        var secret = "synthetic-webhook-secret-1234";
        var integration = await service.CreateAsync(new CreateIntegrationCommand("Demo Webhook", "Webhook", new Dictionary<string, string> { ["secret"] = secret }), owner, CancellationToken.None);
        var payload = "{\"event\":\"appointment.updated\"}";
        var signature = "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();

        Assert.Equal("Processed", (await service.ProcessWebhookAsync(integration.Id, "event-1", signature, payload, CancellationToken.None)).Status);
        Assert.Equal("Duplicate", (await service.ProcessWebhookAsync(integration.Id, "event-1", signature, payload, CancellationToken.None)).Status);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.ProcessWebhookAsync(integration.Id, "event-2", "sha256=bad", payload, CancellationToken.None));
        await service.DeleteAsync(integration.Id, owner, CancellationToken.None);
    }

    [Fact]
    public void Credentials_are_encrypted_and_not_equal_to_plaintext()
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var config = new ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes($"{{\"Integration\":{{\"EncryptionKey\":\"{key}\"}}}}"))).Build();
        var protector = new AesGcmSecretProtector(config);
        var encrypted = protector.Protect("super-secret");
        Assert.NotEqual("super-secret", encrypted);
        Assert.Equal("super-secret", protector.Unprotect(encrypted));
    }

    private static IntegrationService Service(PraxisDbContext db)
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var config = new ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes($"{{\"Integration\":{{\"EncryptionKey\":\"{key}\"}}}}"))).Build();
        var providers = new IntegrationProviderResolver([new MockIntegrationProvider(), new WebhookIntegrationProvider()]);
        return new IntegrationService(db, new AesGcmSecretProtector(config), providers);
    }

    private static async Task<PraxisDbContext> DatabaseAsync()
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Postgres") ?? "Host=localhost;Port=5432;Database=praxisflow;Username=fd";
        var db = new PraxisDbContext(new DbContextOptionsBuilder<PraxisDbContext>().UseNpgsql(connection).Options);
        await db.Database.MigrateAsync();
        return db;
    }
}
