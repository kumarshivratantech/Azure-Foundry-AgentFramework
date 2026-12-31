namespace WebAppAIAgent.Utilities;

public class TextChunker
{
    public static List<string> Split(
        string text,
        int chunkSize = 2000,
        int overlap = 200)
    {
        var chunks = new List<string>();

        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(
                chunkSize,
                text.Length - start);

            chunks.Add(text.Substring(start, length));

            start += chunkSize - overlap;
        }

        return chunks;
    }
}
