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
        var index = new SearchIndex(_options.Value.IndexName)
        {
            Fields =
            {
                new SimpleField("id", SearchFieldDataType.String)
                {
                    IsKey = true,
                },

                new SimpleField("tenantId", SearchFieldDataType.String)
                {
                    IsFilterable = true,
                },

                new SimpleField("documentId", SearchFieldDataType.String)
                {
                    IsFilterable = true
                },

                new SearchableField("filename"),

                new SearchableField("content"),

                new SimpleField("pageNumber", SearchFieldDataType.Int32)
                {
                    IsFilterable = true,
                },

                new SimpleField("uploadedAt", SearchFieldDataType.DateTimeOffset),

                new SearchField("contentVector", SearchFieldDataType.Collection(SearchFieldDataType.Single))
                {
                    IsSearchable = true,
                    VectorSearchDimensions = 1536,
                    VectorSearchProfileName = "vector-profile"
                }
            },

            VectorSearch = new VectorSearch
            {
                Algorithms =
                {
                    new HnswAlgorithmConfiguration("hnsw")
                }
                ,
                Profiles = { new VectorSearchProfile("vector-profile", "hnsw") }
            }
        };

        await _indexClient.CreateOrUpdateIndexAsync(index);
    }
}
