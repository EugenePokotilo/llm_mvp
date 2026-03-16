namespace LlmIntegrationDemo.Models;

/// <summary>
/// Available LLM providers
/// </summary>
public enum LlmProvider
{
    Gemini30Pro,
    Gemini30Flash,
    Gemini25Flash,
    Gemini15Pro,
    Claude35Sonnet,
    Gpt4o,
    Gpt4oMini
}

/// <summary>
/// Configuration for LLM providers
/// </summary>
public class LlmConfiguration
{
    public string? GoogleApiKey { get; set; }
    public string? AnthropicApiKey { get; set; }
    public string? OpenAiApiKey { get; set; }
    public bool UseAzureOpenAi { get; set; }
    public string? AzureOpenAiEndpoint { get; set; }
    public string? AzureOpenAiKey { get; set; }
}
