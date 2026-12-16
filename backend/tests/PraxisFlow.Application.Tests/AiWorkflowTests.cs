using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using PraxisFlow.Application;
using PraxisFlow.Domain;
using PraxisFlow.Infrastructure;

namespace PraxisFlow.Application.Tests;

public sealed class AiWorkflowTests
{
    [Fact]
    public async Task Write_tool_requires_confirmation_before_application_use_case()
    {
        var practice = new FakePracticeService();
        var provider = new SequenceProvider(new AIProviderResponse(null, [new("create", "CreateAppointment", System.Text.Json.JsonSerializer.SerializeToElement(new { patientId = Guid.NewGuid(), doctorName = "Dr. Test", startsAtUtc = DateTime.UtcNow.AddDays(1), endsAtUtc = DateTime.UtcNow.AddDays(1).AddMinutes(30), reason = "Kontrolle" }))]));
        var response = await new AIAssistantService(provider, practice).ProcessAsync(new ChatRequest("Bitte buchen", false), "tester", CancellationToken.None);
        Assert.Contains("bestätigen", response.Reply, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, practice.CreateAppointmentCalls);
    }

    [Fact]
    public async Task Unknown_tool_arguments_are_rejected_before_execution()
    {
        var practice = new FakePracticeService();
        var provider = new SequenceProvider(new AIProviderResponse(null, [new("bad", "FindPatient", System.Text.Json.JsonSerializer.SerializeToElement(new { search = "Anna", patientId = Guid.NewGuid() }))]));

        var response = await new AIAssistantService(provider, practice).ProcessAsync(new ChatRequest("Suche Anna"), "tester", CancellationToken.None);

        Assert.Contains("ungültige Tool-Argumente", response.Reply, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(response.Workflow, item => item.Step == "Tool validation" && item.Status == "failed");
    }

    [Fact]
    public async Task Tool_results_are_returned_to_provider_and_loop_stops_on_final_response()
    {
        var provider = new SequenceProvider(new AIProviderResponse(null, [new("search", "GetPracticeInformation", System.Text.Json.JsonSerializer.SerializeToElement(new { }))]), new AIProviderResponse("Die Praxis ist geöffnet.", []));
        var response = await new AIAssistantService(provider, new FakePracticeService()).ProcessAsync(new ChatRequest("Wann ist die Praxis geöffnet?"), "tester", CancellationToken.None);
        Assert.Equal("Die Praxis ist geöffnet.", response.Reply);
        Assert.Equal(2, provider.CallCount);
        Assert.Contains(response.Workflow, item => item.Step == "Tool execution result" && item.Status == "completed");
    }

    [Fact]
    public async Task Repeated_tool_calls_are_stopped_at_the_iteration_limit()
    {
        var provider = new SequenceProvider(Enumerable.Repeat(new AIProviderResponse(null, [new("loop", "GetPracticeInformation", System.Text.Json.JsonSerializer.SerializeToElement(new { }))]), 8).ToArray());
        var response = await new AIAssistantService(provider, new FakePracticeService()).ProcessAsync(new ChatRequest("loop"), "tester", CancellationToken.None);
        Assert.Contains("Sicherheitsgründen", response.Reply);
        Assert.Equal(5, provider.CallCount);
    }

    [Fact]
    public async Task Duplicate_write_tool_calls_do_not_repeat_the_side_effect()
    {
        var args = System.Text.Json.JsonSerializer.SerializeToElement(new
        {
            patientId = Guid.NewGuid(), doctorName = "Dr. Test", startsAtUtc = DateTime.UtcNow.AddDays(1),
            endsAtUtc = DateTime.UtcNow.AddDays(1).AddMinutes(30), reason = "Kontrolle"
        });
        var provider = new SequenceProvider(
            new AIProviderResponse(null, [new("one", "CreateAppointment", args), new("two", "CreateAppointment", args)]),
            new AIProviderResponse("Der Termin wurde verarbeitet.", []));
        var practice = new FakePracticeService();

        var response = await new AIAssistantService(provider, practice).ProcessAsync(new ChatRequest("Buchen", true), "tester", CancellationToken.None);

        Assert.Equal(1, practice.CreateAppointmentCalls);
        Assert.Contains(response.Workflow, item => item.Status == "skipped" && item.Detail!.Contains("Duplicate", StringComparison.Ordinal));
    }

    [Fact]
    public async Task OpenAI_provider_rejects_malformed_json()
    {
        var handler = new StubHandler(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"choices\":[]}", Encoding.UTF8, "application/json") });
        var provider = new OpenAICompatibleProvider(new HttpClient(handler), Configuration());
        await Assert.ThrowsAsync<AIProviderException>(() => provider.CompleteAsync([new("user", "Hallo")], [], CancellationToken.None));
    }

    [Fact]
    public async Task OpenAI_provider_maps_a_function_call_from_mocked_http()
    {
        var body = "{\"choices\":[{\"message\":{\"content\":null,\"tool_calls\":[{\"id\":\"call-1\",\"function\":{\"name\":\"FindPatient\",\"arguments\":\"{\\\"search\\\":\\\"Anna\\\"}\"}}]}}]}";
        var handler = new StubHandler(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
        var provider = new OpenAICompatibleProvider(new HttpClient(handler), Configuration());

        var response = await provider.CompleteAsync([new("user", "Suche Anna")], [], CancellationToken.None);

        Assert.Single(response.ToolCalls);
        Assert.Equal("FindPatient", response.ToolCalls[0].Name);
        Assert.Equal("Anna", response.ToolCalls[0].Arguments.GetProperty("search").GetString());
    }

    [Fact]
    public async Task OpenAI_provider_maps_http_errors_without_exposing_response_body()
    {
        var handler = new StubHandler(new HttpResponseMessage(HttpStatusCode.TooManyRequests) { Content = new StringContent("secret provider response") });
        var provider = new OpenAICompatibleProvider(new HttpClient(handler), Configuration());
        var exception = await Assert.ThrowsAsync<AIProviderException>(() => provider.CompleteAsync([new("user", "Hallo")], [], CancellationToken.None));
        Assert.DoesNotContain("secret", exception.Message);
    }

    private sealed class SequenceProvider(params AIProviderResponse[] responses) : IAIProvider
    {
        public int CallCount { get; private set; }
        public Task<AIProviderResponse> CompleteAsync(IReadOnlyList<AIMessage> messages, IReadOnlyList<AIToolDefinition> tools, CancellationToken ct) => Task.FromResult(responses[Math.Min(CallCount++, responses.Length - 1)]);
    }

    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    { protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(response); }

    private static Microsoft.Extensions.Configuration.IConfiguration Configuration() => new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes("{\"AI\":{\"Endpoint\":\"https://example.test/chat\",\"Model\":\"demo\",\"ApiKey\":\"secret\"}}"))).Build();

    private sealed class FakePracticeService : IPracticeService
    {
        public int CreateAppointmentCalls { get; private set; }
        public Task<IReadOnlyList<PatientDto>> SearchPatientsAsync(string? search, CancellationToken ct) => Task.FromResult<IReadOnlyList<PatientDto>>([]);
        public Task<PatientDto?> FindPatientAsync(string search, CancellationToken ct) => Task.FromResult<PatientDto?>(null);
        public Task<PatientDto> CreatePatientAsync(CreatePatientCommand command, string actor, CancellationToken ct) => Task.FromResult(new PatientDto(Guid.NewGuid(), command.FirstName, command.LastName, command.BirthDate, command.Email, command.Phone));
        public Task<IReadOnlyList<AppointmentDto>> GetAppointmentsAsync(DateOnly? date, CancellationToken ct) => Task.FromResult<IReadOnlyList<AppointmentDto>>([]);
        public Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentCommand command, string actor, CancellationToken ct) { CreateAppointmentCalls++; return Task.FromResult(new AppointmentDto(Guid.NewGuid(), command.PatientId, "Test Patient", command.DoctorName, command.StartsAtUtc, command.EndsAtUtc, command.Reason, AppointmentStatus.Scheduled)); }
        public Task<AppointmentDto> RescheduleAppointmentAsync(Guid appointmentId, RescheduleAppointmentCommand command, string actor, CancellationToken ct) => throw new NotImplementedException();
        public Task CancelAppointmentAsync(Guid appointmentId, bool confirmed, string actor, CancellationToken ct) => Task.CompletedTask;
        public Task<IReadOnlyList<AppointmentDto>> SearchAvailableAppointmentsAsync(DateTime fromUtc, DateTime toUtc, string? doctorName, CancellationToken ct) => Task.FromResult<IReadOnlyList<AppointmentDto>>([]);
        public Task<DashboardDto> GetDashboardAsync(CancellationToken ct) => Task.FromResult(new DashboardDto(0, 0, 0, 0, []));
        public Task<IReadOnlyList<WorkflowEventDto>> GetActivityAsync(CancellationToken ct) => Task.FromResult<IReadOnlyList<WorkflowEventDto>>([]);
        public PracticeInformationDto GetPracticeInformation() => new("Praxis am Stadtpark", "Berlin", "Europe/Berlin", "08:00-18:00", "Test practice");
    }
}
