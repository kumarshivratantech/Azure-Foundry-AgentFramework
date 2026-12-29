using Microsoft.Agents.AI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Models;
using WebAppAIAgent.Services;

namespace WebAppAIAgent.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AIChatController : ControllerBase
{
    private readonly IFoundryAIAgent _foundryAIAgent;
    private readonly IFoundryAgentSessionStore _foundryAgentSessionStore;
    private readonly IAgentOrchestratorService _agentOrchestratorService;

    public AIChatController(IFoundryAIAgent foundryAIAgent, IFoundryAgentSessionStore foundryAgentSessionStore, IAgentOrchestratorService agentOrchestratorService)
    {
        _foundryAIAgent = foundryAIAgent;
        _foundryAgentSessionStore = foundryAgentSessionStore;
        _agentOrchestratorService = agentOrchestratorService;
    }
    [HttpPost("ProcessChatMessage")]
    public async Task<ActionResult<ChatApiResponse>> ProcessChatMessage([FromBody] ChatRequest chatRequest, CancellationToken cancellationToken = default)
    {
        AIAgent aiAgent = _foundryAIAgent.CreateOrderAgent();

        var session = await _foundryAgentSessionStore.GetOrCreateAsync(aiAgent, chatRequest.ConversationId, cancellationToken);

        var tools = await _agentOrchestratorService.ProcessUserRequestAsync(chatRequest, session, cancellationToken);

        var runOptions = new ChatClientAgentRunOptions(new ChatOptions
        {
            Tools = [.. tools]
        });

        var response = await aiAgent.RunAsync(chatRequest.userMessage, session, runOptions, cancellationToken: cancellationToken);

        await _foundryAgentSessionStore
                        .SaveAsync(aiAgent, chatRequest.ConversationId, session, cancellationToken);

        return Ok(new ChatApiResponse(
                response.Text,
                chatRequest.ConversationId,
                response.Usage?.TotalTokenCount)
        );
    }



}
