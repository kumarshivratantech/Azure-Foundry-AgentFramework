using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using WebAppAIAgent.Agents;
using WebAppAIAgent.Models;
using WebAppAIAgent.Services;
using WebAppAIAgent.Utilities;

namespace WebAppAIAgent.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DocumentsController : ControllerBase
{
    private readonly PdfProcessingService _pdfProcessingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly SearchClient _searchClient;
    private readonly RAGChatAgent _rAGChatAgent;

    public DocumentsController(PdfProcessingService pdfProcessingService, IEmbeddingService embeddingService, SearchClient searchClient, RAGChatAgent rAGChatAgent)
    {
        _pdfProcessingService = pdfProcessingService;
        _embeddingService = embeddingService;
        _searchClient = searchClient;
        _rAGChatAgent = rAGChatAgent;
    }

    [HttpPost("upload_pdf")]
    public async Task<IActionResult> Upload_Pdf(IFormFile formFile, string tenantId)
    {
        if (formFile == null || formFile.Length == 0)
        {
            return BadRequest("Upload a PDF. File should not be empty.");
        }

        if (!String.Equals(Path.GetExtension(formFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Only PDF files are supported.");
        }

        using var stream = formFile.OpenReadStream();
        var listOfPdfPageContentModels = _pdfProcessingService.ExtractText(stream);
        var documentId = Guid.NewGuid().ToString();
        var chunks = RecursiveChunkingService.Split(listOfPdfPageContentModels, documentId: documentId, tenantId: tenantId, fileName: formFile.FileName);


        var documents = new List<DocumentChunkModel>();

        foreach (var chunk in chunks)
        {
            var embedding =
                await _embeddingService.GenerateEmbeddingAsync(chunk.Content);

            documents.Add(new DocumentChunkModel
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = tenantId,
                DocumentId = documentId,
                FileName = Path.GetFileName(formFile.FileName),
                Content = chunk.Content,
                UploadedAt = DateTimeOffset.UtcNow,
                ContentVector = embedding,
                PageNumber = chunk.PageNumber,
                ChunkNumber = chunk.ChunkNumber
            });
        }

        await _searchClient.UploadDocumentsAsync(documents);

        return Ok(new
        {
            DocumentId = documentId,
            TenantId = tenantId,
            TotalChunks = documents.Count,
            Message = "PDF processed successfully."
        });
    }

    [HttpGet("search_request")]
    public async Task<IActionResult> SearchRequest([FromQuery] string query_request, [FromQuery] string tenantId)
    {
        var embedding_request = await _embeddingService.GenerateEmbeddingAsync(query_request);

        var vector_query = new VectorizedQuery(embedding_request)
        {
            KNearestNeighborsCount = 10,
            Fields = { "ContentVector" }
        };

        var options = new SearchOptions
        {
            Size = 10,
            Filter = $"TenantId eq '{tenantId.Trim().Replace("'", "''")}'",
            VectorSearch = new VectorSearchOptions
            {
                Queries = { vector_query },
                FilterMode = VectorFilterMode.PreFilter
            },
            QueryType = SearchQueryType.Semantic,
            SemanticSearch = new SemanticSearchOptions
            {
                SemanticConfigurationName = "policy-semantic-config"
            },
        };

        var searchResponse = await _searchClient.SearchAsync<DocumentChunkModel>(
            query_request,
            options);

        options.Select.Add("DocumentId");
        options.Select.Add("FileName");
        options.Select.Add("Content");
        options.Select.Add("PageNumber");
        options.Select.Add("ChunkNumber");

        var retrievedChunks = new List<RetrievedChunkModel>();

        await foreach (var result in searchResponse.Value.GetResultsAsync())
        {
            retrievedChunks.Add(new RetrievedChunkModel
            {
                DocumentId = result.Document.DocumentId,
                FileName = result.Document.FileName,
                Content = result.Document.Content,
                PageNumber = result.Document.PageNumber,
                SearchScore = result.Score,
                RerankerScore = result.SemanticSearch.RerankerScore
            });
        }

        var selectedChunks = retrievedChunks
                    .Where(x => x.RerankerScore.HasValue)
                    .OrderByDescending(x => x.RerankerScore)
                    .Take(5)
                    .ToList();


        var contextBuilder = new StringBuilder();

        foreach (var chunk in selectedChunks)
        {
            contextBuilder.AppendLine(
                $"Document: {chunk.FileName}");

            contextBuilder.AppendLine(
                $"Page: {chunk.PageNumber}");

            contextBuilder.AppendLine(
                $"Content: {chunk.Content}");

            contextBuilder.AppendLine("--------------------------------");
        }

        string context = contextBuilder.ToString();

        var prompt = $"""
        Answer the following question using the retrieved evidence.

        <retrieved_context>
        {context}
        </retrieved_context>

        <user_question>
        {query_request}
        </user_question>
        """;

        var aiAgent = _rAGChatAgent.CreateRAGAgent();

        var response = await aiAgent.RunAsync(prompt);
        return Ok(response.Text);
    }

}
