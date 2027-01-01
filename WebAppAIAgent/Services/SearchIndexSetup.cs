using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Microsoft.Extensions.Options;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Services;

public class SearchIndexSetup
{
    private readonly SearchIndexClient _indexClient;
    private readonly IOptions<FoundryOptions> _options;

    public SearchIndexSetup(SearchIndexClient indexClient, IOptions<FoundryOptions> options)
    {
        _indexClient = indexClient;
        _options = options;
    }
    public async Task CreateIndexAsync()
    {
        var semanticConfig = new SemanticConfiguration(
            "policy-semantic-config",
            new SemanticPrioritizedFields
            {
                TitleField = new SemanticField("FileName"),

                ContentFields =
                {
                new SemanticField("Content")
                }
            });

        var index = new SearchIndex(_options.Value.IndexName)
        {
            Fields =
        {
            new SimpleField("Id", SearchFieldDataType.String)
            {
                IsKey = true
            },

            new SimpleField("TenantId", SearchFieldDataType.String)
            {
                IsFilterable = true
            },

            new SimpleField("DocumentId", SearchFieldDataType.String)
            {
                IsFilterable = true
            },

            new SearchableField("FileName"),

            new SearchableField("Content"),

            new SimpleField("PageNumber", SearchFieldDataType.Int32)
            {
                IsFilterable = true
            },

            new SimpleField("ChunkNumber", SearchFieldDataType.Int32)
            {
                IsFilterable = true
            },

            new SimpleField("UploadedAt", SearchFieldDataType.DateTimeOffset),

            new SearchField("ContentVector",
                SearchFieldDataType.Collection(SearchFieldDataType.Single))
            {
                IsSearchable = true,
                VectorSearchDimensions = 1536,
                VectorSearchProfileName = "vector-profile"
            }
        },

            SemanticSearch = new SemanticSearch
            {
                Configurations = { semanticConfig },
                DefaultConfigurationName = "policy-semantic-config"
            },

            VectorSearch = new VectorSearch
            {
                Algorithms =
            {
                new HnswAlgorithmConfiguration("hnsw")
            },

                Profiles =
            {
                new VectorSearchProfile("vector-profile", "hnsw")
            }
            }
        };

        await _indexClient.CreateOrUpdateIndexAsync(index);
    }
}
