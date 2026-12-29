namespace WebAppAIAgent.Models;

public sealed record ChatApiResponse(
    string Message,
    string ConversationId,
    long? TotalTokens);
