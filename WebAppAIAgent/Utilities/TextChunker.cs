using Microsoft.SemanticKernel.Text;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Utilities;

#pragma warning disable SKEXP0050
public class RecursiveChunkingService
{
    public static List<DocumentChunkModel> Split(
        List<PdfPageContentModel> pages,
        int chunkSize = 2000,
        int overlap = 200,
        string tenantId = "",
        string documentId = "",
        string fileName = "")
    {
        var result = new List<DocumentChunkModel>();

        int chunkNumber = 1;

        foreach (var page in pages)
        {
            if (string.IsNullOrWhiteSpace(page.Content))
                continue;

            var lines = TextChunker.SplitPlainTextLines(
                page.Content,
                600);

            var chunks = TextChunker.SplitPlainTextParagraphs(
                lines,
                600,
                80);

            foreach (var chunk in chunks)
            {
                result.Add(new DocumentChunkModel
                {
                    Id = Guid.NewGuid().ToString(),
                    TenantId = tenantId,
                    DocumentId = documentId,
                    FileName = fileName,
                    Content = chunk,
                    PageNumber = page.PageNumber,
                    ChunkNumber = chunkNumber++,
                    UploadedAt = DateTimeOffset.UtcNow
                });
            }
        }

        return result;
    }
}
