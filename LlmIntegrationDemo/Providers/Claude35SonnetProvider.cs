using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Services;

namespace LlmIntegrationDemo.Providers;

/// <summary>
/// Anthropic Claude 3.5 Sonnet provider - Best quality text, 200K token context
/// </summary>
public class Claude35SonnetProvider : BaseLlmProvider
{
    public override string ProviderName => "Claude 3.5 Sonnet";
    public override LlmProvider ProviderType => LlmProvider.Claude35Sonnet;
    public override int MaxContextTokens => 200_000;

    private const string ApiUrl = "https://api.anthropic.com/v1/messages";
    private const string ApiVersion = "2023-06-01";

    public Claude35SonnetProvider(HttpClient httpClient, LlmConfiguration config)
        : base(httpClient, config)
    {
    }

    public override bool IsConfigured()
    {
        return !string.IsNullOrEmpty(_config.AnthropicApiKey);
    }

    public override async Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            return new LlmResponse
            {
                Success = false,
                ErrorMessage = "Anthropic API Key is not configured"
            };
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var systemPrompt = BuildSystemPrompt(request.FeatureType);
            var userPrompt = BuildUserPrompt(request);

            var payload = new
            {
                model = "claude-3-5-sonnet-20241022",
                max_tokens = request.MaxTokens,
                system = systemPrompt,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = userPrompt
                    }
                }
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = JsonContent.Create(payload)
            };
            httpRequest.Headers.Add("x-api-key", _config.AnthropicApiKey);
            httpRequest.Headers.Add("anthropic-version", ApiVersion);

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ClaudeResponse>(cancellationToken: cancellationToken);
            sw.Stop();

            if (result?.Content == null || !result.Content.Any())
            {
                return new LlmResponse
                {
                    Success = false,
                    ErrorMessage = "No response from Claude API",
                    ResponseTime = sw.Elapsed,
                    SystemPrompt = systemPrompt,
                    UserPrompt = userPrompt
                };
            }

            var rawText = result.Content[0].Text ?? "";
            var (parsedResult, multipleResults, parseSuccess, parseWarning) = ParseJsonResponse(rawText, request.FeatureType);

            return new LlmResponse
            {
                Success = true,
                Result = parsedResult,
                MultipleResults = multipleResults,
                InputTokens = result.Usage?.InputTokens ?? 0,
                OutputTokens = result.Usage?.OutputTokens ?? 0,
                EstimatedCost = CalculateCost(result.Usage?.InputTokens ?? 0, result.Usage?.OutputTokens ?? 0),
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
        // Claude 3.5 Sonnet pricing
        const decimal inputCostPer1M = 3.00m;
        const decimal outputCostPer1M = 15.00m;
        
        return (inputTokens / 1_000_000m * inputCostPer1M) + (outputTokens / 1_000_000m * outputCostPer1M);
    }
}

// Claude API response models
internal class ClaudeResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("content")]
    public List<ClaudeContent>? Content { get; set; }

    [JsonPropertyName("usage")]
    public ClaudeUsage? Usage { get; set; }
}

internal class ClaudeContent
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

internal class ClaudeUsage
{
    [JsonPropertyName("input_tokens")]
    public int InputTokens { get; set; }

    [JsonPropertyName("output_tokens")]
    public int OutputTokens { get; set; }
}
