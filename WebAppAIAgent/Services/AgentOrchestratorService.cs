using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Enums;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public class AgentOrchestratorService : IAgentOrchestratorService
{
    private readonly IIntentParserAgent _intentParserAgent;
    private readonly ISupervisorAgent _supervisorAgent;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public AgentOrchestratorService(IIntentParserAgent intentParserAgent, ISupervisorAgent supervisorAgent)
    {
        _intentParserAgent = intentParserAgent;
        _supervisorAgent = supervisorAgent;
    }
    public async Task<AITool[]> ProcessUserRequestAsync(ChatRequest chatRequest, AgentSession session, CancellationToken cancellationToken = default)
    {
        AIAgent aiAgent = await _intentParserAgent.GetAIIntentParser(chatRequest, cancellationToken);

        var response = await aiAgent.RunAsync(chatRequest.userMessage, session, cancellationToken: cancellationToken);

        List<IntentParserEnum> intents = JsonSerializer.Deserialize<List<IntentParserEnum>>(response.Text, JsonOptions) ?? [];

        if (intents is not { Count: > 0 })
            throw new InvalidOperationException("No intent was detected.");

        var requiredTools = _supervisorAgent.GetRequiredTool(intents);

        return requiredTools;
    }
}
