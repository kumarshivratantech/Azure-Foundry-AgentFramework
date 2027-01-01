namespace WebAppAIAgent.Models;

public class DocumentChunkModel
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TenantId { get; set; } = "";
    public string DocumentId { get; set; } = "";
    public string FileName { get; set; } = "";
    public string Content { get; set; } = "";
    public int PageNumber { get; set; }
    public int? ChunkNumber { get; set; } = 0;
    public DateTimeOffset UploadedAt { get; set; }
    public float[] ContentVector { get; set; } = [];
}
