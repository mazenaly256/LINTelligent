using System.Text.Json.Serialization;

namespace LINTelligent.Infrastructure.Clients.Gemini.DTOs;

public class GeminiResponse
{
    [JsonPropertyName("choices")]
    public List<GeminiChoice> Choices { get; set; } = new();
}

public class GeminiChoice
{
    [JsonPropertyName("message")]
    public GeminiMessage Message { get; set; } = new();

    [JsonPropertyName("finish_reason")]
    public string? FinishReason { get; set; }
}