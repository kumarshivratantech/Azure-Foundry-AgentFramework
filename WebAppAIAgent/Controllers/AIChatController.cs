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
    private readonly ILogger<AIChatController> _logger;

    public AIChatController(IFoundryAIAgent foundryAIAgent, IFoundryAgentSessionStore foundryAgentSessionStore, ILogger<AIChatController> logger, IAgentOrchestratorService agentOrchestratorService)
    {
        _foundryAIAgent = foundryAIAgent;
        _foundryAgentSessionStore = foundryAgentSessionStore;
        _agentOrchestratorService = agentOrchestratorService;
        _logger = logger;
    }
    [HttpPost("ProcessChatMessage")]
    public async Task<ActionResult<ChatApiResponse>> ProcessChatMessage([FromBody] ChatRequest chatRequest, CancellationToken cancellationToken = default)
    {
        AIAgent aiAgent = _foundryAIAgent.CreateOrderAgent();

        if (chatRequest == null)
        {
            _logger.LogInformation("Request message should not be empty");
            return BadRequest("Request message should not be empty");
        }

        _logger.LogInformation("Chat request. ConversationId: {ConversationId}, MessageLength: {MessageLength}", chatRequest.ConversationId,
                            chatRequest.userMessage?.Length);

        var session = await _foundryAgentSessionStore.GetOrCreateAsync(aiAgent, chatRequest.ConversationId, cancellationToken);

        var tools = await _agentOrchestratorService.ProcessUserRequestAsync(chatRequest, session, cancellationToken);

        var runOptions = new ChatClientAgentRunOptions(new ChatOptions
        {
            Tools = [.. tools]
        });

        var response = await aiAgent.RunAsync(chatRequest.userMessage, session, runOptions, cancellationToken: cancellationToken);

        await _foundryAgentSessionStore
                        .SaveAsync(aiAgent, chatRequest.ConversationId, session, cancellationToken);

        _logger.LogInformation("Chat request completed. ConversationId: {ConversationId}, chat response : {ChatResponse}, MessageLength: {MessageLength}", chatRequest.ConversationId, response.Text,
                            response.Usage?.TotalTokenCount);

        return Ok(new ChatApiResponse(
                response.Text,
                chatRequest.ConversationId,
                response.Usage?.TotalTokenCount)
        );
    }



}
