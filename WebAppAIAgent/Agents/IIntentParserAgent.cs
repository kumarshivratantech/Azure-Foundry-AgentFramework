using Microsoft.Agents.AI;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Agents;

public interface IIntentParserAgent
{
    Task<AIAgent> GetAIIntentParser(ChatRequest chatRequest, CancellationToken cancellationToken = default);
}