using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AIChatController : ControllerBase
{
    private readonly IFoundryAIAgent _foundryAIAgent;
    private readonly FoundryAgentSessionStore _foundryAgentSessionStore;

    public AIChatController(IFoundryAIAgent foundryAIAgent, FoundryAgentSessionStore foundryAgentSessionStore)
    {
        _foundryAIAgent = foundryAIAgent;
        _foundryAgentSessionStore = foundryAgentSessionStore;
    }
    [HttpPost]
    public async Task<ActionResult<ChatResponse>> ProcessChatMessage([FromBody] ChatRequest chatRequest, CancellationToken cancellationToken = default)
    {
        AIAgent aiAgent = await _foundryAIAgent.GetChatMessage();

        var session = await _foundryAgentSessionStore.GetOrCreateAsync(aiAgent, chatRequest.ConversationId, cancellationToken);

        var response = await aiAgent.RunAsync(chatRequest.userMessage, session, cancellationToken: cancellationToken);

        await _foundryAgentSessionStore
                        .SaveAsync(aiAgent, chatRequest.ConversationId, session, cancellationToken);

        return Ok(new
        {
            Message = response.Text,
            ConversationId = chatRequest.ConversationId
        });
    }
}
