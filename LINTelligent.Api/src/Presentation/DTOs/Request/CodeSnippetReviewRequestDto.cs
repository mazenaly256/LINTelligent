namespace LINTelligent.Presentation.DTOs.Request;

public class CodeSnippetReviewRequestDto
{
    public string? CodeSnippet { get; set; } = null!;

    public string Language { get; set; } = null!;

    public string? WebhookUrl { get; set; }
}
