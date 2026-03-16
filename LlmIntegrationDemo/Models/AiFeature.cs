namespace LlmIntegrationDemo.Models;

/// <summary>
/// Type of AI feature to execute
/// </summary>
public enum AiFeatureType
{
    GenerateTitles,
    ExpandDescription,
    Rewrite,
    MakeShorter,
    MakeLonger,
    ChangeToneFormal,
    ChangeToneFriendly,
    FixGrammar,
    Summarize
}

/// <summary>
/// Request to LLM provider
/// </summary>
public class LlmRequest
{
    public AiFeatureType FeatureType { get; set; }
    public WorkItem CurrentItem { get; set; } = new();
    public string? SelectedText { get; set; } // For editing features
    public int MaxTokens { get; set; } = 1000;
}

/// <summary>
/// Response from LLM provider
/// </summary>
public class LlmResponse
{
    public bool Success { get; set; }
    public string? Result { get; set; }
    public List<string>? MultipleResults { get; set; } // For title generation (3-5 options)
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal EstimatedCost { get; set; }
    public TimeSpan ResponseTime { get; set; }
    public string? ErrorMessage { get; set; }
    
    // Detailed tracking for debugging and transparency
    public string? SystemPrompt { get; set; }
    public string? UserPrompt { get; set; }
    public string? RawResponse { get; set; }
    public bool ParsedSuccessfully { get; set; } = true;
    public string? ParsingWarning { get; set; }
}
