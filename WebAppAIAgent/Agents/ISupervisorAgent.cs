using Microsoft.Extensions.AI;
using WebAppAIAgent.Enums;

namespace WebAppAIAgent.Agents;

public interface ISupervisorAgent
{
    AITool[] GetAllAIAgent();
    AITool[] GetRequiredTool(List<IntentParserEnum> intentParserEnums);
}