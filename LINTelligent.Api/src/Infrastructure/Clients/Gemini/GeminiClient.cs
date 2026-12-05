using LINTelligent.Application.Contracts.DTOs;
using LINTelligent.Application.Contracts.Interfaces;
using LINTelligent.Infrastructure.Clients.Gemini.DTOs;
using System.Net.Http.Headers;

namespace LINTelligent.Infrastructure.Clients.Gemini;

public class GeminiClient : ILLMClient
{
    private readonly string _apiKey;
    private readonly string _systemPrompt;
    private readonly HttpClient _httpClient;

    public GeminiClient(IConfiguration configuration, IHttpClientFactory httpClientFactory)
    {
        _apiKey = configuration["LLM:API_KEY"]
            ?? throw new KeyNotFoundException("LLM API key is not found.");

        _systemPrompt = configuration["LLM:SYSTEM_PROMPT"]
            ?? throw new KeyNotFoundException("System prompt is not found.");

        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri(configuration["LLM:HOST"]
            ?? throw new KeyNotFoundException("LLM Host address is not found."));

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task<LLMResponseDto> GetCodeReviewReportAsync(string language, string codeSnippet, CancellationToken ct)
    {
        var geminiRequest = new GeminiRequest
        {
            Model = "gemini-3.5-flash-lite",
            Messages = new List<GeminiMessage>
            {
                new GeminiMessage { Role = "system", Content = _systemPrompt },
                new GeminiMessage { Role = "user", Content = $"Language: {language}\n\nCode:\n{codeSnippet}" }
            },
            Stream = false
        };

        var httpResponse = await _httpClient.PostAsJsonAsync("/v1beta/openai/chat/completions", geminiRequest, ct);
        httpResponse.EnsureSuccessStatusCode();
        var geminiResponse = await httpResponse.Content.ReadFromJsonAsync<GeminiResponse>(ct);

        var choice = geminiResponse?.Choices.FirstOrDefault();

        return new LLMResponseDto
        {
            CodeReviewReport = choice?.Message.Content ?? string.Empty,
            SuccessfulRequest = choice?.FinishReason == "stop"
        };
    }
}