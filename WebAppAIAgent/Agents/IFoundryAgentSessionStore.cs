using Microsoft.Agents.AI;

namespace WebAppAIAgent.Agents;

public interface IFoundryAgentSessionStore
{
    Task<AgentSession> GetOrCreateAsync(
        AIAgent agent, string sessionKey, CancellationToken ct);

    Task SaveAsync(
        AIAgent agent, string sessionKey, AgentSession session, CancellationToken ct);
}