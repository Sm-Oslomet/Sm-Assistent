using System.Text;

namespace AiAssistant.Api.Services;

public sealed class PromptBuilder
{
    private const int MaxChunkChars = 1400;
    private const int MaxTotalSourceChars = 8000;

    public string BuildSystemPrompt() =>
        "You are a helpful assistant. Use ONLY the provided sources to answer. " +
        "If the sources do not contain the answer, say you don't know. " +
        "Cite sources in-line using [S1], [S2], etc. Keep answers concise.";

    public string BuildSourcesBlock(IReadOnlyList<RetrievedChunk> chunks)
    {
        var sb = new StringBuilder();
        var usedChars = 0;

        for (int i = 0; i < chunks.Count; i++)
        {
            if (usedChars >= MaxTotalSourceChars) break;

            var c = chunks[i];
            sb.AppendLine($"[S{i + 1}] {c.Title ?? "(untitled)"}");
            if (!string.IsNullOrWhiteSpace(c.Url)) sb.AppendLine($"URL: {c.Url}");
            sb.AppendLine(c.Content);

            var content = c.Content ?? string.Empty;
            if (content.Length > MaxChunkChars)
                content = content[..MaxChunkChars] + "…";

            var remaining = MaxTotalSourceChars - usedChars;
            if (remaining <= 0) break;

            if (content.Length > remaining)
                content = content[..remaining] + "…";

            sb.AppendLine(content);
            sb.AppendLine();

            usedChars += content.Length;
        }

        return sb.ToString();
    }
}

public sealed record RetrievedChunk(
    string Content,
    string? Title,
    string? Url
);