namespace WebAppAIAgent.Models;

public class RetrievedChunkModel
{
    public string DocumentId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string Content { get; set; } = "";
    public int PageNumber { get; set; }
    public double? SearchScore { get; set; }
    public double? RerankerScore { get; set; }
}
