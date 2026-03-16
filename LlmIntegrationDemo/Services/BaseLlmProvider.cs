using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using LlmIntegrationDemo.Models;

namespace LlmIntegrationDemo.Services;

/// <summary>
/// Base class for LLM providers with common functionality
/// </summary>
public abstract class BaseLlmProvider : ILlmProvider
{
    protected readonly HttpClient _httpClient;
    protected readonly LlmConfiguration _config;

    public abstract string ProviderName { get; }
    public abstract LlmProvider ProviderType { get; }
    public abstract int MaxContextTokens { get; }

    protected BaseLlmProvider(HttpClient httpClient, LlmConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public abstract Task<LlmResponse> ExecuteAsync(LlmRequest request, CancellationToken cancellationToken = default);
    public abstract bool IsConfigured();

    /// <summary>
    /// Build system prompt based on feature type with strict JSON output requirements
    /// </summary>
    protected string BuildSystemPrompt(AiFeatureType featureType)
    {
        return featureType switch
        {
            AiFeatureType.GenerateTitles => 
                """
                You are an experienced Product Owner and Project Manager. Generate 3-5 concise, professional title options for a task based on the provided context.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "titles": ["Title Option 1", "Title Option 2", "Title Option 3", "Title Option 4", "Title Option 5"]
                }
                
                Rules:
                - Titles must be clear, actionable, and reflect the task's purpose
                - Each title must be under 80 characters
                - Use Title Case
                - Return 3-5 options
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.ExpandDescription => 
                """
                You are an experienced Product Owner writing detailed task descriptions. Expand the provided draft into a well-structured, comprehensive description.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "expandedText": "The complete expanded description here..."
                }
                
                Rules:
                - Include relevant details from hierarchical context (parent objectives, stream)
                - Structure: Purpose, Acceptance Criteria (if applicable), Technical Notes (if applicable)
                - Use professional, clear language
                - Keep between 100-500 characters
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.Rewrite => 
                """
                You are a professional technical writer. Rewrite the provided text to improve clarity and professionalism.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "rewrittenText": "The improved version here..."
                }
                
                Rules:
                - Maintain the original meaning and key information
                - Improve clarity and flow
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.MakeShorter => 
                """
                You are a professional editor. Make the provided text more concise while retaining all essential information and key points.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "shortenedText": "The concise version here..."
                }
                
                Rules:
                - Retain all essential information
                - Remove redundancy and verbosity
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.MakeLonger => 
                """
                You are a professional technical writer. Expand the provided text with more detail and context while maintaining focus and relevance.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "expandedText": "The detailed version here..."
                }
                
                Rules:
                - Add relevant context and detail
                - Maintain focus and relevance
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.ChangeToneFormal => 
                """
                You are a professional business writer. Rewrite the provided text in a formal, professional tone suitable for business documentation.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "formalText": "The formal version here..."
                }
                
                Rules:
                - Use formal, professional language
                - Maintain the original meaning
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.ChangeToneFriendly => 
                """
                You are a friendly team communicator. Rewrite the provided text in a friendly, approachable tone while remaining professional.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "friendlyText": "The friendly version here..."
                }
                
                Rules:
                - Use friendly, approachable language
                - Maintain professionalism
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.FixGrammar => 
                """
                You are a professional copy editor. Fix all spelling and grammar errors in the provided text.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "correctedText": "The corrected version here..."
                }
                
                Rules:
                - Fix all spelling and grammar errors
                - Maintain the original meaning and structure
                - Return ONLY the JSON object above, nothing else
                """,

            AiFeatureType.Summarize => 
                """
                You are a professional summarizer. Create a concise summary of the provided text, capturing the key points and main ideas.
                
                CRITICAL: Respond ONLY with valid JSON. No markdown, no explanations, no extra text.
                
                Required JSON format:
                {
                  "summary": "The concise summary here..."
                }
                
                Rules:
                - Capture key points and main ideas
                - Be concise (2-3 sentences max)
                - Return ONLY the JSON object above, nothing else
                """,

            _ => throw new ArgumentException($"Unsupported feature type: {featureType}")
        };
    }

    /// <summary>
    /// Parse JSON response and extract content based on feature type
    /// </summary>
    protected (string result, List<string>? multipleResults, bool success, string? warning) ParseJsonResponse(
        string rawResponse, AiFeatureType featureType)
    {
        try
        {
            // Try to parse as JSON directly
            var jsonDoc = JsonDocument.Parse(rawResponse);
            var root = jsonDoc.RootElement;

            return featureType switch
            {
                AiFeatureType.GenerateTitles => ParseTitles(root),
                AiFeatureType.ExpandDescription => (GetJsonString(root, "expandedText"), null, true, null),
                AiFeatureType.Rewrite => (GetJsonString(root, "rewrittenText"), null, true, null),
                AiFeatureType.MakeShorter => (GetJsonString(root, "shortenedText"), null, true, null),
                AiFeatureType.MakeLonger => (GetJsonString(root, "expandedText"), null, true, null),
                AiFeatureType.ChangeToneFormal => (GetJsonString(root, "formalText"), null, true, null),
                AiFeatureType.ChangeToneFriendly => (GetJsonString(root, "friendlyText"), null, true, null),
                AiFeatureType.FixGrammar => (GetJsonString(root, "correctedText"), null, true, null),
                AiFeatureType.Summarize => (GetJsonString(root, "summary"), null, true, null),
                _ => (rawResponse, null, false, "Unknown feature type")
            };
        }
        catch (JsonException)
        {
            // Try to extract JSON from markdown code blocks
            var extracted = ExtractJsonFromMarkdown(rawResponse);
            if (extracted != null)
            {
                return ParseJsonResponse(extracted, featureType);
            }

            // Fallback: try to parse without JSON
            return FallbackParse(rawResponse, featureType);
        }
    }

    private (string result, List<string>? multipleResults, bool success, string? warning) ParseTitles(JsonElement root)
    {
        if (root.TryGetProperty("titles", out var titlesElement) && titlesElement.ValueKind == JsonValueKind.Array)
        {
            var titles = new List<string>();
            foreach (var title in titlesElement.EnumerateArray())
            {
                if (title.ValueKind == JsonValueKind.String)
                {
                    titles.Add(title.GetString() ?? "");
                }
            }

            if (titles.Any())
            {
                var result = string.Join("\n", titles.Select((t, i) => $"{i + 1}. {t}"));
                return (result, titles, true, null);
            }
        }

        return ("", null, false, "Could not parse titles array from JSON");
    }

    private string GetJsonString(JsonElement root, string propertyName)
    {
        if (root.TryGetProperty(propertyName, out var element) && element.ValueKind == JsonValueKind.String)
        {
            return element.GetString() ?? "";
        }
        return "";
    }

    private string? ExtractJsonFromMarkdown(string response)
    {
        // Try to extract JSON from ```json code blocks
        var jsonMatch = Regex.Match(response, @"```(?:json)?\s*(\{.*?\})\s*```", RegexOptions.Singleline);
        if (jsonMatch.Success)
        {
            return jsonMatch.Groups[1].Value;
        }

        // Try to find JSON object anywhere in the response
        var objectMatch = Regex.Match(response, @"\{[^{}]*(?:\{[^{}]*\}[^{}]*)*\}", RegexOptions.Singleline);
        if (objectMatch.Success)
        {
            return objectMatch.Value;
        }

        return null;
    }

    private (string result, List<string>? multipleResults, bool success, string? warning) FallbackParse(
        string rawResponse, AiFeatureType featureType)
    {
        if (featureType == AiFeatureType.GenerateTitles)
        {
            // Try to extract bullet points or numbered lists
            var lines = rawResponse.Split('\n')
                .Select(l => l.Trim())
                .Where(l => l.StartsWith("*") || l.StartsWith("-") || Regex.IsMatch(l, @"^\d+\."))
                .Select(l => Regex.Replace(l, @"^[\*\-\d\.]+\s*\*?\*?", "").Trim())
                .Where(l => !string.IsNullOrEmpty(l) && l.Length < 100)
                .Take(5)
                .ToList();

            if (lines.Any())
            {
                var result = string.Join("\n", lines.Select((t, i) => $"{i + 1}. {t}"));
                return (result, lines, false, "Parsed from non-JSON format (numbered/bulleted list)");
            }
        }

        // For other features, try to extract the first substantial paragraph
        var cleaned = Regex.Replace(rawResponse, @"```[a-z]*\n?", "");
        cleaned = Regex.Replace(cleaned, @"\*\*[^*]+\*\*", ""); // Remove bold
        cleaned = Regex.Replace(cleaned, @"^#+\s+.*$", "", RegexOptions.Multiline); // Remove headers

        var paragraphs = cleaned.Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => p.Length > 20)
            .ToList();

        if (paragraphs.Any())
        {
            return (paragraphs[0], null, false, "Parsed from non-JSON format (extracted first paragraph)");
        }

        return (rawResponse, null, false, "Could not parse - using raw response");
    }

    /// <summary>
    /// Build user prompt with context
    /// </summary>
    protected string BuildUserPrompt(LlmRequest request)
    {
        var sb = new StringBuilder();

        // For editing features, work with selected text
        if (!string.IsNullOrEmpty(request.SelectedText))
        {
            sb.AppendLine("Text to process:");
            sb.AppendLine(request.SelectedText);
            return sb.ToString();
        }

        // Build hierarchical context
        var item = request.CurrentItem;
        
        // Add stream context if available
        var stream = GetAncestor(item, WorkItemType.Stream);
        if (stream != null)
        {
            sb.AppendLine($"Stream: {stream.Title}");
            if (!string.IsNullOrEmpty(stream.Description))
                sb.AppendLine($"Stream Context: {stream.Description}");
            sb.AppendLine();
        }

        // Add objective context if available
        var objective = GetAncestor(item, WorkItemType.Objective);
        if (objective != null)
        {
            sb.AppendLine($"Objective: {objective.Title}");
            if (!string.IsNullOrEmpty(objective.Description))
                sb.AppendLine($"Objective Context: {objective.Description}");
            sb.AppendLine();
        }

        // Add predecessor context
        if (item.Predecessors.Any())
        {
            sb.AppendLine("Related Predecessors:");
            foreach (var pred in item.Predecessors.Take(3)) // Limit to avoid token overflow
            {
                sb.AppendLine($"- {pred.Title}");
                if (!string.IsNullOrEmpty(pred.Description))
                    sb.AppendLine($"  {pred.Description.Substring(0, Math.Min(100, pred.Description.Length))}...");
            }
            sb.AppendLine();
        }

        // Add current item
        sb.AppendLine("Current Task:");
        if (!string.IsNullOrEmpty(item.Title))
            sb.AppendLine($"Title: {item.Title}");
        
        if (!string.IsNullOrEmpty(item.Description))
        {
            sb.AppendLine($"Draft: {item.Description}");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Get ancestor of specific type
    /// </summary>
    private WorkItem? GetAncestor(WorkItem item, WorkItemType type)
    {
        var current = item.Parent;
        while (current != null)
        {
            if (current.Type == type)
                return current;
            current = current.Parent;
        }
        return null;
    }

    /// <summary>
    /// Measure execution time
    /// </summary>
    protected async Task<(LlmResponse response, TimeSpan elapsed)> MeasureExecutionAsync(
        Func<Task<LlmResponse>> action)
    {
        var sw = Stopwatch.StartNew();
        var response = await action();
        sw.Stop();
        response.ResponseTime = sw.Elapsed;
        return (response, sw.Elapsed);
    }
}
