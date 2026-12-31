using UglyToad.PdfPig;

namespace WebAppAIAgent.Services;

public class PdfProcessingService
{
    public string ExtractText(Stream stream)
    {
        using var document = PdfDocument.Open(stream);

        var result = new List<string>();

        foreach (var page in document.GetPages())
        {
            result.Add(page.Text);
        }

        return string.Join("\n", result);
    }
}
