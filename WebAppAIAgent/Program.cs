using Azure.AI.Projects;
using Azure.Identity;
using Azure.Monitor.OpenTelemetry.AspNetCore;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Embeddings;
using Scalar.AspNetCore;
using System.ClientModel.Primitives;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Repositories;
using WebAppAIAgent.Services;
using WebAppAIAgent.Tools;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent;

public class Program
{
    public async static Task Main(string[] args)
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
#pragma warning disable OPENAI001
        builder.Services.AddSingleton<EmbeddingClient>(sp =>
        {
            var o = sp.GetRequiredService<IOptions<FoundryOptions>>().Value;

            return new EmbeddingClient(
                model: o.EmbeddingDeployment,
                authenticationPolicy: new BearerTokenPolicy(
                    new AzureCliCredential(), "https://ai.azure.com/.default"),
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(o.OpenAIEndpoint)
                });
        });

#pragma warning restore OPENAI001

        builder.Services.AddSingleton<SearchIndexClient>(options =>
        {
            var foundryOptions = options.GetRequiredService<IOptions<FoundryOptions>>().Value;
            var searchIndexClient = new SearchIndexClient(new Uri(foundryOptions.AzureSearchEndpoint), new DefaultAzureCredential());
            return searchIndexClient;
        });

        builder.Services.AddSingleton<SearchClient>(options =>
        {
            var foundryOptions = options.GetRequiredService<IOptions<FoundryOptions>>().Value;
            var searchClient = new SearchClient(new Uri(foundryOptions.AzureSearchEndpoint), foundryOptions.IndexName, new DefaultAzureCredential());
            return searchClient;
        });

        builder.Services.AddScoped<PdfProcessingService>();
        builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();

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
        builder.Services.AddScoped<SearchIndexSetup>();
        builder.Services.AddScoped<RAGChatAgent>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var indexSetup =
                scope.ServiceProvider.GetRequiredService<SearchIndexSetup>();

            await indexSetup.CreateIndexAsync();
        }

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
