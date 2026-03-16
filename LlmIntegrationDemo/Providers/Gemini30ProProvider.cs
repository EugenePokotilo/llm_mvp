using System.Diagnostics;
using System.Net.Http.Json;
using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Services;

namespace LlmIntegrationDemo.Providers;

/// <summary>
/// Google Gemini 3.0 Pro provider - Best for deep reasoning, 10M token context
/// </summary>
public class Gemini30ProProvider : BaseLlmProvider
{
    public override string ProviderName => "Gemini 3.1 Pro";
    public override LlmProvider ProviderType => LlmProvider.Gemini30Pro;
    public override int MaxContextTokens => 2_000_000;

    private const string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-pro-preview:generateContent";

    public Gemini30ProProvider(HttpClient httpClient, LlmConfiguration config)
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
                    responseMimeType = "application/json"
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
        // Gemini 3.0 Pro pricing (higher than Flash)
        const decimal inputCostPer1M = 1.25m;
        const decimal outputCostPer1M = 5.00m;
        
        return (inputTokens / 1_000_000m * inputCostPer1M) + (outputTokens / 1_000_000m * outputCostPer1M);
    }
}
