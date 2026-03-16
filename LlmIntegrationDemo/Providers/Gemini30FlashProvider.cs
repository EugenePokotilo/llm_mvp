using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Services;

namespace LlmIntegrationDemo.Providers;

/// <summary>
/// Google Gemini 3.0 Flash provider - Fast, low cost, 1M token context
/// </summary>
public class Gemini30FlashProvider : BaseLlmProvider
{
    public override string ProviderName => "Gemini 3.0 Flash";
    public override LlmProvider ProviderType => LlmProvider.Gemini30Flash;
    public override int MaxContextTokens => 1_000_000;

    private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent";

    public Gemini30FlashProvider(HttpClient httpClient, LlmConfiguration config)
        : base(httpClient, config)
    {
    }

    public override bool IsConfigured()
    {
        return !string.IsNullOrEmpty(_config.GoogleApiKey);
    }

    public override async Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            return new LlmResponse
            {
                Success = false,
                ErrorMessage = "Google API Key is not configured"
            };
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var systemPrompt = BuildSystemPrompt(request.FeatureType);
            var userPrompt = BuildUserPrompt(request);

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = userPrompt } }
                    }
                },
                systemInstruction = new
                {
                    parts = new[] { new { text = systemPrompt } }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = request.MaxTokens,
                    topP = 0.95,
                    responseMimeType = "application/json" // Force JSON output
                }
            };

            var url = $"{ApiUrl}?key={_config.GoogleApiKey}";
            var response = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<GeminiResponse>(cancellationToken: cancellationToken);
            sw.Stop();

            if (result?.Candidates == null || !result.Candidates.Any())
            {
                return new LlmResponse
                {
                    Success = false,
                    ErrorMessage = "No response from Gemini API",
                    ResponseTime = sw.Elapsed,
                    SystemPrompt = systemPrompt,
                    UserPrompt = userPrompt
                };
            }

            var rawText = result.Candidates[0].Content?.Parts?.FirstOrDefault()?.Text ?? "";
            
            // Parse JSON response
            var (parsedResult, multipleResults, parseSuccess, parseWarning) = ParseJsonResponse(rawText, request.FeatureType);

            return new LlmResponse
            {
                Success = true,
                Result = parsedResult,
                MultipleResults = multipleResults,
                InputTokens = result.UsageMetadata?.PromptTokenCount ?? 0,
                OutputTokens = result.UsageMetadata?.CandidatesTokenCount ?? 0,
                EstimatedCost = CalculateCost(result.UsageMetadata?.PromptTokenCount ?? 0, result.UsageMetadata?.CandidatesTokenCount ?? 0),
                ResponseTime = sw.Elapsed,
                SystemPrompt = systemPrompt,
                UserPrompt = userPrompt,
                RawResponse = rawText,
                ParsedSuccessfully = parseSuccess,
                ParsingWarning = parseWarning
            };
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new LlmResponse
            {
                Success = false,
                ErrorMessage = $"Error: {ex.Message}",
                ResponseTime = sw.Elapsed
            };
        }
    }

    private decimal CalculateCost(int inputTokens, int outputTokens)
    {
        // Gemini 3.0 Flash pricing (example - update with actual pricing)
        const decimal inputCostPer1M = 0.075m;
        const decimal outputCostPer1M = 0.30m;
        
        return (inputTokens / 1_000_000m * inputCostPer1M) + (outputTokens / 1_000_000m * outputCostPer1M);
    }
}

// Gemini API response models
internal class GeminiResponse
{
    [JsonPropertyName("candidates")]
    public List<GeminiCandidate>? Candidates { get; set; }

    [JsonPropertyName("usageMetadata")]
    public GeminiUsageMetadata? UsageMetadata { get; set; }
}

internal class GeminiCandidate
{
    [JsonPropertyName("content")]
    public GeminiContent? Content { get; set; }
}

internal class GeminiContent
{
    [JsonPropertyName("parts")]
    public List<GeminiPart>? Parts { get; set; }
}

internal class GeminiPart
{
    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

internal class GeminiUsageMetadata
{
    [JsonPropertyName("promptTokenCount")]
    public int PromptTokenCount { get; set; }

    [JsonPropertyName("candidatesTokenCount")]
    public int CandidatesTokenCount { get; set; }

    [JsonPropertyName("totalTokenCount")]
    public int TotalTokenCount { get; set; }
}
