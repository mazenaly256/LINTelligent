using System.Text.Json.Serialization;

namespace LINTelligent.Infrastructure.Clients.Gemini.DTOs;

public class GeminiRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("messages")]
    public List<GeminiMessage> Messages { get; set; } = new();


    [JsonPropertyName("stream")]
    public bool Stream { get; set; } = false;
}

public class GeminiMessage
{
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;
}