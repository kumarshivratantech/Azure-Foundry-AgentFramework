using Azure.AI.Projects;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Options;
using WebAppAIAgent.Constants;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Agents;

public class RAGChatAgent
{
    private readonly AIProjectClient _aIProjectClient;
    private readonly FoundryOptions _options;

    public RAGChatAgent(AIProjectClient aIProjectClient,
        IOptions<FoundryOptions> options)
    {
        _aIProjectClient = aIProjectClient;
        _options = options.Value;
    }

    public AIAgent CreateRAGAgent()
    {
        return _aIProjectClient.AsAIAgent(
            model: _options.DeploymentName,
            instructions: RAGInstructions.RAGAgentInstructions,
            name: "RAGAgent",
            description: "Answers enterprise policy questions using retrieved documents.")
            .AsBuilder()
            .UseOpenTelemetry(sourceName: "RAGAgent.Telemetry")
            .Build();
    }
}
