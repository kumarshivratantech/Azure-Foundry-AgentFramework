namespace WebAppAIAgent.Models;

public class SearchDocumentModel
{
    public string Id { get; set; } = "";
    public string TenantId { get; set; } = "";
    public string DocumentId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Content { get; set; } = "";
    public int PageNumber { get; set; }
    public int ChunkNumber { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
    public float[] ContentVector { get; set; } = [];
}
