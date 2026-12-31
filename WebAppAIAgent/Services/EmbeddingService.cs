using Azure.AI.Projects;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Services;

public class EmbeddingService : IEmbeddingService
{
    private readonly AIProjectClient _aIProjectClient;
    private readonly IOptions<FoundryOptions> _options;
    private readonly ILogger<EmbeddingService> _logger;
    private readonly EmbeddingClient _embeddingClient;

    public EmbeddingService(AIProjectClient aIProjectClient, IOptions<FoundryOptions> options, ILogger<EmbeddingService> logger, EmbeddingClient embeddingClient)
    {
        _aIProjectClient = aIProjectClient;
        _options = options;
        _logger = logger;
        _embeddingClient = embeddingClient;
        //_embeddingClient = _aIProjectClient.GetAzureOpenAIEmbeddingClient(_options.Value.EmbeddingDeployment);
    }
    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var response = await _embeddingClient.GenerateEmbeddingAsync(text);
        float[] vector = response.Value.ToFloats().ToArray();
        _logger.LogInformation($"Vector dimensions: {vector.Length}");
        return vector;
    }
}
