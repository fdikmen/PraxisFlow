using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PraxisFlow.Domain;

namespace PraxisFlow.Application;

public sealed class IntegrationService(IPracticeDb db, ISecretProtector protector, IIntegrationProviderResolver providers) : IIntegrationService
{
    public async Task<IReadOnlyList<IntegrationDto>> ListAsync(string owner, CancellationToken ct)
        => await db.Integrations.AsNoTracking().Where(x => x.Owner == owner).OrderBy(x => x.Name).Select(x => new IntegrationDto(x.Id, x.Name, x.ProviderType, x.Enabled, x.Status, x.LastConnectionTestUtc, x.LastSuccessfulSyncUtc, x.LastError, ConfigurationKeys(x.EncryptedConfiguration))).ToListAsync(ct);

    public async Task<IntegrationDetailDto?> GetAsync(Guid id, string owner, CancellationToken ct)
    {
        var integration = await db.Integrations.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id && x.Owner == owner, ct);
        return integration is null ? null : await DetailAsync(integration, ct);
    }

    public async Task<IntegrationDto> CreateAsync(CreateIntegrationCommand command, string owner, CancellationToken ct)
    {
        Validate(command.Name, command.ProviderType, command.Configuration);
        _ = providers.Resolve(command.ProviderType);
        var integration = new Integration(owner, command.Name.Trim(), command.ProviderType, protector.Protect(JsonSerializer.Serialize(command.Configuration)), command.Enabled);
        db.Integrations.Add(integration); db.Activities.Add(new ActivityLog(owner, "IntegrationCreated", command.ProviderType)); await db.SaveChangesAsync(ct);
        return Map(integration);
    }

    public async Task<IntegrationDto> UpdateAsync(Guid id, UpdateIntegrationCommand command, string owner, CancellationToken ct)
    {
        Validate(command.Name, command.ProviderType, command.Configuration);
        _ = providers.Resolve(command.ProviderType);
        var integration = await Owned(id, owner, ct); integration.Update(command.Name.Trim(), command.ProviderType, protector.Protect(JsonSerializer.Serialize(command.Configuration)), command.Enabled); db.Activities.Add(new ActivityLog(owner, "IntegrationUpdated", integration.ProviderType)); await db.SaveChangesAsync(ct); return Map(integration);
    }

    public async Task<IntegrationDto> SetEnabledAsync(Guid id, bool enabled, string owner, CancellationToken ct)
    { var integration = await Owned(id, owner, ct); integration.SetEnabled(enabled); db.Activities.Add(new ActivityLog(owner, enabled ? "IntegrationEnabled" : "IntegrationDisabled", integration.ProviderType)); await db.SaveChangesAsync(ct); return Map(integration); }

    public async Task DeleteAsync(Guid id, string owner, CancellationToken ct)
    { var integration = await Owned(id, owner, ct); db.Integrations.Remove(integration); db.Activities.Add(new ActivityLog(owner, "IntegrationDeleted", integration.ProviderType)); await db.SaveChangesAsync(ct); }

    public async Task<IntegrationDetailDto> TestConnectionAsync(Guid id, string owner, CancellationToken ct)
    {
        var integration = await Owned(id, owner, ct); if (!integration.Enabled) throw new DomainException("Die Integration ist deaktiviert.");
        var execution = new IntegrationExecution(id, "ConnectionTest"); db.IntegrationExecutions.Add(execution); await db.SaveChangesAsync(ct);
        var timer = Stopwatch.StartNew();
        try { var result = await providers.Resolve(integration.ProviderType).TestConnectionAsync(Configuration(integration), ct); timer.Stop(); execution.Complete(result, (int)Math.Min(timer.ElapsedMilliseconds, int.MaxValue)); integration.ConnectionSucceeded(); await db.SaveChangesAsync(ct); return (await DetailAsync(integration, ct))!; }
        catch (Exception ex) when (ex is DomainException or InvalidOperationException or CryptographicException)
        { timer.Stop(); execution.Fail(ex.Message, (int)Math.Min(timer.ElapsedMilliseconds, int.MaxValue)); integration.ConnectionFailed(ex.Message); await db.SaveChangesAsync(ct); return (await DetailAsync(integration, ct))!; }
    }

    public async Task<WebhookProcessingResult> ProcessWebhookAsync(Guid id, string eventId, string signature, string payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(eventId) || eventId.Length > 200 || string.IsNullOrWhiteSpace(signature)) throw new DomainException("Webhook-Event und Signatur sind erforderlich.");
        var integration = await db.Integrations.SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw new KeyNotFoundException("Integration nicht gefunden.");
        if (!integration.Enabled || !string.Equals(integration.ProviderType, "Webhook", StringComparison.OrdinalIgnoreCase)) throw new DomainException("Webhook ist für diese Integration nicht aktiviert.");
        if (!providers.Resolve(integration.ProviderType).VerifyWebhookSignature(Configuration(integration), payload, signature)) throw new UnauthorizedAccessException("Ungültige Webhook-Signatur.");
        if (await db.IntegrationWebhookEvents.AnyAsync(x => x.IntegrationId == id && x.EventId == eventId, ct)) return new("Duplicate", eventId);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
        var webhook = new IntegrationWebhookEvent(id, eventId, hash); db.IntegrationWebhookEvents.Add(webhook); var execution = new IntegrationExecution(id, "Webhook"); db.IntegrationExecutions.Add(execution);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException)
        {
            // Detach only the failed insert graph so this scoped unit of work can safely inspect the winner.
            db.IntegrationWebhookEvents.Entry(webhook).State = EntityState.Detached;
            db.IntegrationExecutions.Entry(execution).State = EntityState.Detached;
            if (await db.IntegrationWebhookEvents.AnyAsync(x => x.IntegrationId == id && x.EventId == eventId, ct)) return new("Duplicate", eventId);
            throw;
        }
        webhook.Complete(); execution.Complete("Webhook verarbeitet", 0); integration.ConnectionSucceeded(); await db.SaveChangesAsync(ct); return new("Processed", eventId);
    }

    private async Task<Integration> Owned(Guid id, string owner, CancellationToken ct) => await db.Integrations.SingleOrDefaultAsync(x => x.Id == id && x.Owner == owner, ct) ?? throw new KeyNotFoundException("Integration nicht gefunden.");
    private async Task<IntegrationDetailDto> DetailAsync(Integration integration, CancellationToken ct) => new(Map(integration), await db.IntegrationExecutions.AsNoTracking().Where(x => x.IntegrationId == integration.Id).OrderByDescending(x => x.StartedAtUtc).Take(20).Select(x => new IntegrationExecutionDto(x.Id, x.Operation, x.Status, x.Error, x.Detail, x.StartedAtUtc, x.CompletedAtUtc, x.DurationMs)).ToListAsync(ct));
    private IReadOnlyDictionary<string, string> Configuration(Integration integration) => JsonSerializer.Deserialize<Dictionary<string, string>>(protector.Unprotect(integration.EncryptedConfiguration)) ?? new();
    private static IntegrationDto Map(Integration x) => new(x.Id, x.Name, x.ProviderType, x.Enabled, x.Status, x.LastConnectionTestUtc, x.LastSuccessfulSyncUtc, x.LastError, ConfigurationKeys(x.EncryptedConfiguration));
    private static IReadOnlyList<string> ConfigurationKeys(string encrypted) => ["configured"];
    private static void Validate(string name, string type, IReadOnlyDictionary<string, string> config) { if (string.IsNullOrWhiteSpace(name) || name.Length > 120) throw new DomainException("Ein gültiger Name ist erforderlich."); if (type is not ("Mock" or "Webhook")) throw new DomainException("Dieser Integrationstyp wird nicht unterstützt."); if (config.Count > 20) throw new DomainException("Zu viele Konfigurationsfelder."); if (type == "Webhook" && (!config.TryGetValue("secret", out var secret) || secret.Length < 16)) throw new DomainException("Webhook benötigt ein Secret mit mindestens 16 Zeichen."); }
}
