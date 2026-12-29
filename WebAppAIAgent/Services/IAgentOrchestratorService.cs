using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public interface IAgentOrchestratorService
{
    Task<AITool[]> ProcessUserRequestAsync(ChatRequest chatRequest, AgentSession session, CancellationToken cancellationToken = default);
}