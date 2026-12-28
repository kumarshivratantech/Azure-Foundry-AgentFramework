using Microsoft.Agents.AI;

namespace WebAppAIAgent.Agents;

public interface IFoundryAIAgent
{
    Task<AIAgent> GetChatMessage();
}
