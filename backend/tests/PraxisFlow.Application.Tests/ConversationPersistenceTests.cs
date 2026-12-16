using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using PraxisFlow.Application;
using PraxisFlow.Infrastructure;

namespace PraxisFlow.Application.Tests;

public sealed class ConversationPersistenceTests
{
    [Fact]
    public async Task Conversation_history_is_owned_and_keeps_message_order()
    {
        await using var db = await CreateDatabaseAsync();
        var service = new ConversationService(db);
        var owner = $"owner-{Guid.NewGuid():N}@example.test";
        var otherOwner = $"other-{Guid.NewGuid():N}@example.test";
        var created = await service.CreateAsync(owner, CancellationToken.None);
        var first = await service.BeginExecutionAsync(owner, created.Id, "request-1", "Hallo", CancellationToken.None);
        await service.AppendAssistantResultAsync(created.Id, first.Workflow.Id, "Guten Tag", [], [], "Completed", null, 2, CancellationToken.None);
        var second = await service.BeginExecutionAsync(owner, created.Id, "request-2", "Welche Öffnungszeiten gelten?", CancellationToken.None);
        await service.AppendAssistantResultAsync(created.Id, second.Workflow.Id, "Montag bis Freitag", [], [], "Completed", null, 3, CancellationToken.None);

        var detail = await service.GetAsync(created.Id, owner, CancellationToken.None);
        Assert.NotNull(detail);
        Assert.Equal(["user", "assistant", "user", "assistant"], detail!.Messages.Select(x => x.Role));
        Assert.Null(await service.GetAsync(created.Id, otherOwner, CancellationToken.None));
        await service.DeleteAsync(created.Id, owner, CancellationToken.None);
    }

    [Fact]
    public async Task Retried_request_is_returned_without_creating_a_second_workflow()
    {
        await using var db = await CreateDatabaseAsync();
        var service = new ConversationService(db);
        var owner = $"retry-{Guid.NewGuid():N}@example.test";
        var created = await service.CreateAsync(owner, CancellationToken.None);
        var first = await service.BeginExecutionAsync(owner, created.Id, "same-request", "Termin bitte", CancellationToken.None);
        await service.AppendAssistantResultAsync(created.Id, first.Workflow.Id, "Erledigt", [], [], "Completed", null, 1, CancellationToken.None);
        var retry = await service.BeginExecutionAsync(owner, created.Id, "same-request", "Termin bitte", CancellationToken.None);
        var detail = await service.GetAsync(created.Id, owner, CancellationToken.None);

        Assert.True(retry.Existing);
        Assert.Equal(first.Workflow.Id, retry.Workflow.Id);
        Assert.Single(detail!.Workflows);
        Assert.Equal(2, detail.Messages.Count);
        await service.DeleteAsync(created.Id, owner, CancellationToken.None);
    }

    [Fact]
    public async Task Failed_workflow_is_persisted_with_error_information()
    {
        await using var db = await CreateDatabaseAsync();
        var service = new ConversationService(db);
        var owner = $"failure-{Guid.NewGuid():N}@example.test";
        var created = await service.CreateAsync(owner, CancellationToken.None);
        var execution = await service.BeginExecutionAsync(owner, created.Id, "failed-request", "Suche", CancellationToken.None);
        await service.AppendAssistantResultAsync(created.Id, execution.Workflow.Id, "Nicht verfügbar", [], [], "Failed", "Provider timeout", 19, CancellationToken.None);

        var detail = await service.GetAsync(created.Id, owner, CancellationToken.None);
        Assert.Equal("Failed", detail!.Workflows.Single().Status);
        Assert.Equal("Provider timeout", detail.Workflows.Single().Error);
        await service.DeleteAsync(created.Id, owner, CancellationToken.None);
    }

    private static async Task<PraxisDbContext> CreateDatabaseAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Postgres") ?? "Host=localhost;Port=5432;Database=praxisflow;Username=fd";
        var options = new DbContextOptionsBuilder<PraxisDbContext>().UseNpgsql(connectionString).Options;
        var db = new PraxisDbContext(options);
        await db.Database.MigrateAsync();
        return db;
    }
}
