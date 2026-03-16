using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Providers;

namespace LlmIntegrationDemo.Services;

/// <summary>
/// Factory to create and manage LLM providers
/// </summary>
public class LlmProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<LlmProvider, ILlmProvider> _providers;

    public LlmProviderFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _providers = new Dictionary<LlmProvider, ILlmProvider>();
    }

    public ILlmProvider GetProvider(LlmProvider providerType)
    {
        if (_providers.TryGetValue(providerType, out var cachedProvider))
        {
            return cachedProvider;
        }

        ILlmProvider provider = providerType switch
        {
            LlmProvider.Gemini30Pro => _serviceProvider.GetRequiredService<Gemini30ProProvider>(),
            LlmProvider.Gemini30Flash => _serviceProvider.GetRequiredService<Gemini30FlashProvider>(),
            LlmProvider.Gemini25Flash => _serviceProvider.GetRequiredService<Gemini25FlashProvider>(),
            LlmProvider.Gemini15Pro => _serviceProvider.GetRequiredService<Gemini15ProProvider>(),
            LlmProvider.Claude35Sonnet => _serviceProvider.GetRequiredService<Claude35SonnetProvider>(),
            LlmProvider.Gpt4o => _serviceProvider.GetRequiredService<Gpt4oProvider>(),
            LlmProvider.Gpt4oMini => _serviceProvider.GetRequiredService<Gpt4oMiniProvider>(),
            _ => throw new ArgumentException($"Unknown provider type: {providerType}")
        };

        _providers[providerType] = provider;
        return provider;
    }

    public IEnumerable<ILlmProvider> GetAllProviders()
    {
        return Enum.GetValues<LlmProvider>()
            .Select(GetProvider)
            .ToList();
    }

    public IEnumerable<ILlmProvider> GetConfiguredProviders()
    {
        return GetAllProviders()
            .Where(p => p.IsConfigured())
            .ToList();
    }
}
