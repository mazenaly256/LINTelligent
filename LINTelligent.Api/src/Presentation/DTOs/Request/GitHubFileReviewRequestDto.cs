namespace LINTelligent.Presentation.DTOs.Request;

public class GitHubFileReviewRequestDto
{
    public string? GitHubUserContentFileUrl { get; set; }

    public string Language { get; set; } = null!;

    public string? WebhookUrl { get; set; }
}
