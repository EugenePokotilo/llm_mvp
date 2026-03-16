using LlmIntegrationDemo.Models;

namespace LlmIntegrationDemo.Services;

/// <summary>
/// Interface for all LLM providers
/// </summary>
public interface ILlmProvider
{
    string ProviderName { get; }
    LlmProvider ProviderType { get; }
    int MaxContextTokens { get; }
    
    /// <summary>
    /// Execute an AI feature request
    /// </summary>
    Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Check if the provider is properly configured
    /// </summary>
    bool IsConfigured();
}
