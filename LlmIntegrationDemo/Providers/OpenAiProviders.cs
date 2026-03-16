using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Services;

namespace LlmIntegrationDemo.Providers;

/// <summary>
/// OpenAI GPT-4o provider - Stable business logic, 128K token context
/// </summary>
public class Gpt4oProvider : BaseLlmProvider
{
    public override string ProviderName => "GPT-4o";
    public override LlmProvider ProviderType => LlmProvider.Gpt4o;
    public override int MaxContextTokens => 128_000;

    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";

    public Gpt4oProvider(HttpClient httpClient, LlmConfiguration config)
        : base(httpClient, config)
    {
    }

    public override bool IsConfigured()
    {
        return !string.IsNullOrEmpty(_config.OpenAiApiKey);
    }

    public override async Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            return new LlmResponse
            {
                Success = false,
                ErrorMessage = "OpenAI API Key is not configured"
            };
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var systemPrompt = BuildSystemPrompt(request.FeatureType);
            var userPrompt = BuildUserPrompt(request);

            var payload = new
            {
                model = "gpt-4o",
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                max_tokens = request.MaxTokens,
                temperature = 0.7,
                response_format = new { type = "json_object" } // Force JSON output
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = JsonContent.Create(payload)
            };
            httpRequest.Headers.Add("Authorization", $"Bearer {_config.OpenAiApiKey}");

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OpenAiResponse>(cancellationToken: cancellationToken);
            sw.Stop();

            if (result?.Choices == null || !result.Choices.Any())
            {
                return new LlmResponse
                {
                    Success = false,
                    ErrorMessage = "No response from OpenAI API",
                    ResponseTime = sw.Elapsed,
                    SystemPrompt = systemPrompt,
                    UserPrompt = userPrompt
                };
            }

            var rawText = result.Choices[0].Message?.Content ?? "";
            var (parsedResult, multipleResults, parseSuccess, parseWarning) = ParseJsonResponse(rawText, request.FeatureType);

            return new LlmResponse
            {
                Success = true,
                Result = parsedResult,
                MultipleResults = multipleResults,
                InputTokens = result.Usage?.PromptTokens ?? 0,
                OutputTokens = result.Usage?.CompletionTokens ?? 0,
                EstimatedCost = CalculateCost(result.Usage?.PromptTokens ?? 0, result.Usage?.CompletionTokens ?? 0),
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
        // GPT-4o pricing
        const decimal inputCostPer1M = 2.50m;
        const decimal outputCostPer1M = 10.00m;
        
        return (inputTokens / 1_000_000m * inputCostPer1M) + (outputTokens / 1_000_000m * outputCostPer1M);
    }
}

/// <summary>
/// OpenAI GPT-4o mini provider - Very cheap and fast, 128K token context
/// </summary>
public class Gpt4oMiniProvider : BaseLlmProvider
{
    public override string ProviderName => "GPT-4o mini";
    public override LlmProvider ProviderType => LlmProvider.Gpt4oMini;
    public override int MaxContextTokens => 128_000;

    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";

    public Gpt4oMiniProvider(HttpClient httpClient, LlmConfiguration config)
        : base(httpClient, config)
    {
    }

    public override bool IsConfigured()
    {
        return !string.IsNullOrEmpty(_config.OpenAiApiKey);
    }

    public override async Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            return new LlmResponse
            {
                Success = false,
                ErrorMessage = "OpenAI API Key is not configured"
            };
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var systemPrompt = BuildSystemPrompt(request.FeatureType);
            var userPrompt = BuildUserPrompt(request);

            var payload = new
            {
                model = "gpt-4o-mini",
                messages = new object[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                max_tokens = request.MaxTokens,
                temperature = 0.7,
                response_format = new { type = "json_object" }
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
            {
                Content = JsonContent.Create(payload)
            };
            httpRequest.Headers.Add("Authorization", $"Bearer {_config.OpenAiApiKey}");

            var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OpenAiResponse>(cancellationToken: cancellationToken);
            sw.Stop();

            if (result?.Choices == null || !result.Choices.Any())
            {
                return new LlmResponse
                {
                    Success = false,
                    ErrorMessage = "No response from OpenAI API",
                    ResponseTime = sw.Elapsed,
                    SystemPrompt = systemPrompt,
                    UserPrompt = userPrompt
                };
            }

            var rawText = result.Choices[0].Message?.Content ?? "";
            var (parsedResult, multipleResults, parseSuccess, parseWarning) = ParseJsonResponse(rawText, request.FeatureType);

            return new LlmResponse
            {
                Success = true,
                Result = parsedResult,
                MultipleResults = multipleResults,
                InputTokens = result.Usage?.PromptTokens ?? 0,
                OutputTokens = result.Usage?.CompletionTokens ?? 0,
                EstimatedCost = CalculateCost(result.Usage?.PromptTokens ?? 0, result.Usage?.CompletionTokens ?? 0),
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
        // GPT-4o mini pricing (much cheaper)
        const decimal inputCostPer1M = 0.15m;
        const decimal outputCostPer1M = 0.60m;
        
        return (inputTokens / 1_000_000m * inputCostPer1M) + (outputTokens / 1_000_000m * outputCostPer1M);
    }
}

// OpenAI API response models
internal class OpenAiResponse
{
    [JsonPropertyName("choices")]
    public List<OpenAiChoice>? Choices { get; set; }

    [JsonPropertyName("usage")]
    public OpenAiUsage? Usage { get; set; }
}

internal class OpenAiChoice
{
    [JsonPropertyName("message")]
    public OpenAiMessage? Message { get; set; }
}

internal class OpenAiMessage
{
    [JsonPropertyName("content")]
    public string? Content { get; set; }
}

internal class OpenAiUsage
{
    [JsonPropertyName("prompt_tokens")]
    public int PromptTokens { get; set; }

    [JsonPropertyName("completion_tokens")]
    public int CompletionTokens { get; set; }

    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; set; }
}
