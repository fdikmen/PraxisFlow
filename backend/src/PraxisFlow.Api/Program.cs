using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using PraxisFlow.Application;
using PraxisFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
builder.Services.AddScoped<FluentValidation.IValidator<CreatePatientCommand>, CreatePatientValidator>(); builder.Services.AddScoped<FluentValidation.IValidator<CreateAppointmentCommand>, CreateAppointmentValidator>(); builder.Services.AddInfrastructure(builder.Configuration);
var key = Encoding.UTF8.GetBytes(builder.Configuration["Auth:SigningKey"] ?? "PraxisFlow-local-demo-signing-key-change-me-2026");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = false, ValidateAudience = false, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(key), ValidateLifetime = true });
builder.Services.AddAuthorization(); builder.Services.AddSignalR(); builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    options.AddPolicy("webhook", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
}); builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
var app = builder.Build();
using (var scope = app.Services.CreateScope()) await SeedData.InitializeAsync(scope.ServiceProvider.GetRequiredService<PraxisDbContext>(), CancellationToken.None);
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    context.Response.ContentType = "application/problem+json";
    context.Response.StatusCode = feature?.Error switch { UnauthorizedAccessException => StatusCodes.Status401Unauthorized, FluentValidation.ValidationException => StatusCodes.Status400BadRequest, KeyNotFoundException => StatusCodes.Status404NotFound, PraxisFlow.Domain.DomainException => StatusCodes.Status409Conflict, Microsoft.EntityFrameworkCore.DbUpdateException => StatusCodes.Status409Conflict, _ => StatusCodes.Status500InternalServerError };
    await context.Response.WriteAsJsonAsync(new { title = "Die Anfrage konnte nicht verarbeitet werden.", detail = context.Response.StatusCode == 500 ? "Ein interner Fehler ist aufgetreten." : feature?.Error.Message });
}));
app.Use(async (context, next) => { context.Response.Headers["X-Content-Type-Options"] = "nosniff"; context.Response.Headers["X-Frame-Options"] = "DENY"; context.Response.Headers["Referrer-Policy"] = "no-referrer"; await next(); }); app.UseSwagger(); app.UseSwaggerUI(); app.UseCors(); app.UseRateLimiter(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.MapHub<UpdatesHub>("/hubs/updates"); app.Run();

public partial class Program { }
public sealed class UpdatesHub : Microsoft.AspNetCore.SignalR.Hub { }
