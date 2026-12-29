using Azure.AI.Projects;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Options;
using WebAppAIAgent.Constants;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Agents;

public class FoundryAIAgent : IFoundryAIAgent
{
    private readonly AIProjectClient _aIProjectClient;
    private readonly FoundryOptions _options;

    public FoundryAIAgent(AIProjectClient aIProjectClient,
        IOptions<FoundryOptions> options)
    {
        _aIProjectClient = aIProjectClient;
        _options = options.Value;
    }

    public AIAgent CreateOrderAgent()
    {
        return _aIProjectClient.AsAIAgent(
            model: _options.DeploymentName,
            instructions: OrderInstructions.OrderAgentInstructions,
            name: "OrderAgent",
            description: "Order related information")
            .AsBuilder()
            .UseOpenTelemetry(sourceName: "OrderAgent.Telemetry")
            .Build();
    }
}
