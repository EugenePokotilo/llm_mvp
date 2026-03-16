# LLM Integration Demo - Setup Instructions

## Overview

This Blazor WebAssembly application allows you to test and compare 7 different LLM providers with various AI features. The application includes pre-configured presets and supports hierarchical work item context.

## Supported LLM Providers

1. **Gemini 3.1 Pro** - Latest Gemini Pro with advanced reasoning, 2M token context
2. **Gemini 3.0 Flash** - Fast and efficient, 1M token context (recommended for quick tests)
3. **Gemini 2.5 Flash** - Stable balanced performance, 1M token context
4. **Gemini 2.5 Pro** - Stable high-quality model, 2M token context
5. **Claude 3.5 Sonnet** - Best quality text, 200K token context
6. **GPT-4o** - Stable business logic, 128K token context
7. **GPT-4o mini** - Very cheap and fast, 128K token context

## Supported AI Features

- **Generate Titles** - Creates 3-5 title options based on context
- **Expand Description** - Expands draft into structured description
- **Rewrite** - Improves clarity and professionalism
- **Make Shorter** - Condenses text while retaining key points
- **Make Longer** - Expands text with more detail
- **Change Tone (Formal/Friendly)** - Adjusts writing style
- **Fix Grammar** - Corrects spelling and grammar errors
- **Summarize** - Creates concise summary

## Prerequisites

- .NET 8 SDK installed
- API keys for the LLM providers you want to test

## Setup Instructions

### 1. Configure API Keys

Copy the example configuration file and add your API keys:

```bash
cd LlmIntegrationDemo/wwwroot
cp appsettings.example.json appsettings.json
```

Edit `wwwroot/appsettings.json` and add your API keys (see provider-specific instructions below).

**⚠️ Important**: Never commit `appsettings.json` with real API keys to version control. The `.gitignore` file is configured to exclude it.

### 2. Get API Keys

#### Google Gemini (for all 4 Gemini models)

1. Go to [Google AI Studio](https://aistudio.google.com/)
2. Sign in with your Google account
3. Click **"Get API Key"** in the left sidebar
4. Click **"Create API Key"**
5. Copy the API key and paste it in `appsettings.json` as `GoogleApiKey`

**Configuration in appsettings.json:**
```json
{
  "GoogleApiKey": "AIzaSy...your-key-here"
}
```

**Cost Information:**
- Gemini 3.0 Flash: $0.075/1M input tokens, $0.30/1M output tokens
- Gemini 3.0 Pro: $1.25/1M input tokens, $5.00/1M output tokens
- Fully functional free tier available for testing

#### Anthropic Claude

1. Go to [Anthropic Console](https://console.anthropic.com/)
2. Sign up or sign in
3. Navigate to **"API Keys"** section
4. Click **"Create Key"**
5. Give it a name (e.g., "LLM Demo")
6. Copy the API key and paste it in `appsettings.json` as `AnthropicApiKey`

**Configuration in appsettings.json:**
```json
{
  "AnthropicApiKey": "sk-ant-...your-key-here"
}
```

**Cost Information:**
- Claude 3.5 Sonnet: $3.00/1M input tokens, $15.00/1M output tokens
- $5 free credit for new accounts

#### OpenAI (GPT-4o and GPT-4o mini)

**Option A: OpenAI Direct API**

1. Go to [OpenAI Platform](https://platform.openai.com/)
2. Sign up or sign in
3. Navigate to **"API Keys"** section
4. Click **"Create new secret key"**
5. Give it a name and set permissions
6. Copy the API key and paste it in `appsettings.json` as `OpenAiApiKey`

**Configuration in appsettings.json:**
```json
{
  "OpenAiApiKey": "sk-proj-...your-key-here",
  "UseAzureOpenAi": false
}
```

**Option B: Azure OpenAI (for enterprise with non-retention policy)**

1. Go to [Azure Portal](https://portal.azure.com/)
2. Create an **Azure OpenAI** resource
3. Deploy **gpt-4o** and **gpt-4o-mini** models
4. Get your endpoint URL and API key from the resource
5. Configure in `appsettings.json`

**Configuration in appsettings.json:**
```json
{
  "UseAzureOpenAi": true,
  "AzureOpenAiEndpoint": "https://your-resource.openai.azure.com/",
  "AzureOpenAiKey": "your-azure-key-here"
}
```

**Cost Information:**
- GPT-4o: $2.50/1M input tokens, $10.00/1M output tokens
- GPT-4o mini: $0.15/1M input tokens, $0.60/1M output tokens
- $5 free credit for new OpenAI accounts

### 3. Run the Application

```bash
cd /Users/ypokotylo/code/llm_mvp/LlmIntegrationDemo
dotnet run
```

The application will open in your browser at `https://localhost:5001` or `http://localhost:5000`.

## Application Structure

```
LlmIntegrationDemo/
├── Models/              # Domain models (WorkItem, Request/Response, etc.)
├── Services/            # Core services (Provider abstraction, Factory, Presets)
├── Providers/           # LLM provider implementations (7 providers)
├── Pages/               # Blazor pages (Home.razor - main UI)
├── wwwroot/
│   ├── appsettings.json         # Your API keys (gitignored)
│   └── appsettings.example.json # Template for configuration
└── Program.cs           # Service registration
```

## Using the Application

### 1. Select Provider
Choose one of the 7 LLM providers from the left panel. Providers without configured API keys will show a "Not Configured" badge.

### 2. Choose AI Feature
Select the AI feature you want to test (Generate Titles, Expand Description, etc.)

### 3. Load a Preset
Click one of the 10 pre-configured presets to populate the input fields with realistic task data. Each preset includes:
- Task title and description
- Hierarchical context (Stream → Objective → Task)
- Predecessor dependencies

### 4. Modify Input (Optional)
You can edit the title, description, or context before executing the request.

### 5. Execute Request
Click the "🚀 Execute AI Request" button to send the request to the selected LLM provider.

### 6. View Results
The right panel shows:
- Generated content (titles, expanded description, or edited text)
- Response time (latency)
- Token usage (input/output)
- Estimated cost

## Presets Included

1. **Simple Task** - Basic task without hierarchy
2. **Task with Objective** - Task with parent objective context
3. **Task with Full Hierarchy** - Complete Stream → Objective → Task
4. **Task with Predecessors** - Shows dependency relationships
5. **Complex Notification System** - Rich multi-level context
6. **Bug Fix Task** - Maintenance/defect scenario
7. **API Integration** - Third-party integration scenario
8. **Security Task** - Security enhancement with dependencies
9. **Performance Task** - Optimization scenario
10. **Data Migration** - Complex migration with multiple predecessors

## Architecture

### Provider Pattern
Each LLM provider implements the `ILlmProvider` interface and extends `BaseLlmProvider`, which contains:
- Common prompt building logic
- Hierarchical context aggregation
- System prompt templates for each AI feature
- Response measurement utilities

### Configuration
API keys are stored in `wwwroot/appsettings.json` and loaded at startup. The `.gitignore` file ensures they're not committed to version control.

### Dependency Injection
All providers and services are registered in `Program.cs` using .NET's built-in DI container.

## Troubleshooting

### "Not Configured" Badge
**Problem**: Provider shows "Not Configured" badge  
**Solution**: Ensure you've added the correct API key in `wwwroot/appsettings.json` and restarted the app

### API Error Messages
**Problem**: "401 Unauthorized" or "Invalid API Key"  
**Solution**: Verify your API key is correct and has the necessary permissions

### CORS Errors
**Problem**: Browser console shows CORS errors  
**Solution**: This is a Blazor WASM app making direct API calls. Some providers may require server-side proxying for production use.

### Slow Response Times
**Problem**: Requests taking longer than expected  
**Solution**: 
- Gemini models are generally faster than Claude/GPT
- Try Gemini 3.0 Flash for the fastest responses
- Large context windows increase processing time

### Rate Limiting
**Problem**: "429 Too Many Requests" error  
**Solution**: 
- Wait before retrying
- Check your provider's rate limits
- Consider upgrading to a paid tier

## Cost Management Tips

1. **Start with free tiers**: Both Google (Gemini) and OpenAI offer free credits
2. **Use cheaper models first**: Try GPT-4o mini or Gemini Flash before expensive models
3. **Monitor token usage**: The app displays input/output tokens and estimated cost for each request
4. **Limit context**: Shorter prompts = lower costs

## Security Notes

- ⚠️ **Never commit API keys** to version control
- Use environment variables for production deployments
- Implement rate limiting for production use
- Consider server-side proxying to hide API keys from client
- Review each provider's data retention policies

## Next Steps

1. Test with different providers to compare quality and speed
2. Try all AI features with various presets
3. Compare costs across providers
4. Customize presets for your specific use cases
5. Extend with additional LLM providers or features

## License

This is a demo application for testing LLM integrations. Modify and use as needed for your projects.

## Support

For issues or questions about specific LLM providers, refer to their official documentation:
- [Google Gemini API Docs](https://ai.google.dev/docs)
- [Anthropic Claude API Docs](https://docs.anthropic.com/)
- [OpenAI API Docs](https://platform.openai.com/docs)
