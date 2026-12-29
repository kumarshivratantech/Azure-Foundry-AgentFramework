using Microsoft.Agents.AI;

namespace WebAppAIAgent.Agents;

public interface IFoundryAIAgent
{
    AIAgent CreateOrderAgent();
}
