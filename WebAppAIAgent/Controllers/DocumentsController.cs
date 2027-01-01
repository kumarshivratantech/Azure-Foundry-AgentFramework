using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using Microsoft.AspNetCore.Mvc;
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

    public DocumentsController(PdfProcessingService pdfProcessingService, IEmbeddingService embeddingService, SearchClient searchClient)
    {
        _pdfProcessingService = pdfProcessingService;
        _embeddingService = embeddingService;
        _searchClient = searchClient;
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
        var text = _pdfProcessingService.ExtractText(stream);

        var chunks = TextChunker.Split(text);

        var documentId = Guid.NewGuid().ToString();
        var documents = new List<DocumentChunkModel>();

        foreach (var chunk in chunks)
        {
            var embedding =
                await _embeddingService.GenerateEmbeddingAsync(chunk);

            documents.Add(new DocumentChunkModel
            {
                Id = Guid.NewGuid().ToString(),
                TenantId = tenantId,
                DocumentId = documentId,
                FileName = Path.GetFileName(formFile.FileName),
                Content = chunk,
                UploadedAt = DateTimeOffset.UtcNow,
                ContentVector = embedding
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
            Fields = { "contentVector" }
        };

        var options = new SearchOptions
        {
            Size = 10,
            Filter = $"tenantId eq '{tenantId.Trim().Replace("'", "''")}'",
            VectorSearch = new VectorSearchOptions
            {
                Queries = { vector_query },
                FilterMode = VectorFilterMode.PreFilter
            },
        };

        var results = await _searchClient.SearchAsync<DocumentChunkModel>(
            query_request,
            options);

        var response = new List<object>();

        await foreach (var result in results.Value.GetResultsAsync())
        {
            response.Add(new
            {
                result.Document.DocumentId,
                result.Document.FileName,
                result.Document.Content,
                result.Document.PageNumber,
                Score = result.Score
            });
        }

        return Ok(response);
    }

}
