using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using WebAppAIAgent.Models;

namespace WebAppAIAgent.Services;

public class PdfProcessingService
{
    public List<PdfPageContentModel> ExtractText(Stream stream)
    {
        var pages = new List<PdfPageContentModel>();

        using var document = PdfDocument.Open(stream);

        foreach (var page in document.GetPages())
        {
            var text = ContentOrderTextExtractor.GetText(page);

            pages.Add(new PdfPageContentModel
            {
                PageNumber = page.Number,
                Content = text
            });
        }

        return pages;
    }
}
