using Azure.AI.Projects;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Repositories;
using WebAppAIAgent.Services;
using WebAppAIAgent.Tools;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddOptions<FoundryOptions>()
            .BindConfiguration(FoundryOptions.FoundryOptionsName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        builder.Services.AddSingleton<AIProjectClient>(options =>
        {
            var foundryOptions = options.GetRequiredService<IOptions<FoundryOptions>>().Value;
            return new AIProjectClient(new Uri(foundryOptions.ProjectEndpoint), new DefaultAzureCredential());
        });

        builder.Services.AddOpenTelemetry()
            .UseAzureMonitor(options =>
            {
                options.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
            })
            .WithTracing(t => t.AddSource("OrderAgent.Telemetry"))
            .WithMetrics(t => t.AddMeter("OrderAgent.Telemetry"));

        builder.Services.AddScoped<IOrderRepository, OrderRepository>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IFoundryAIAgent, FoundryAIAgent>();
        builder.Services.AddScoped<IOrderTools, OrderTools>();
        builder.Services.AddScoped<IShippingRepository, ShippingRepository>();
        builder.Services.AddScoped<IShippingTools, ShippingTools>();
        builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
        builder.Services.AddScoped<ICustomerTools, CustomerTools>();
        builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
        builder.Services.AddScoped<IInventoryService, InventoryService>();
        builder.Services.AddScoped<IInventoryTools, InventoryTools>();
        builder.Services.AddScoped<ICustomerService, CustomerService>();

        builder.Services.AddScoped<ISupervisorAgent, SupervisorAgent>();
        builder.Services.AddScoped<IIntentParserAgent, IntentParserAgent>();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSingleton<IFoundryAgentSessionStore, FoundryAgentSessionStore>();
        builder.Services.AddScoped<IAgentOrchestratorService, AgentOrchestratorService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
