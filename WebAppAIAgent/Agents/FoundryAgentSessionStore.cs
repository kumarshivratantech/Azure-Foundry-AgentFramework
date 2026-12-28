using Microsoft.Agents.AI;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace WebAppAIAgent.Agents;

public sealed class FoundryAgentSessionStore(IDistributedCache cache) : IFoundryAgentSessionStore
{
    private static readonly DistributedCacheEntryOptions Options = new()
    {
        SlidingExpiration = TimeSpan.FromMinutes(30),
        AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(4)
    };

    public async Task<AgentSession> GetOrCreateAsync(
        AIAgent agent, string sessionKey, CancellationToken ct)
    {
        var json = await cache.GetStringAsync(Key(agent, sessionKey), ct);

        if (json is null)
            return await agent.CreateSessionAsync(ct);

        try
        {
            var state = JsonSerializer.Deserialize<JsonElement>(json);
            return await agent.DeserializeSessionAsync(state, cancellationToken: ct);
        }
        catch (JsonException)
        {
            return await agent.CreateSessionAsync(ct);
        }
    }

    public async Task SaveAsync(
        AIAgent agent, string sessionKey, AgentSession session, CancellationToken ct)
    {
        var state = await agent.SerializeSessionAsync(session, cancellationToken: ct);

        await cache.SetStringAsync(Key(agent, sessionKey), state.GetRawText(), Options, ct);
    }

    private static string Key(AIAgent agent, string sessionKey) => $"agent-session:{agent.Name}:{sessionKey}";
}
