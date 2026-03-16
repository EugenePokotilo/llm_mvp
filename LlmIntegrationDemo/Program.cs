using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using LlmIntegrationDemo;
using LlmIntegrationDemo.Models;
using LlmIntegrationDemo.Services;
using LlmIntegrationDemo.Providers;
using Microsoft.Extensions.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient
builder.Services.AddScoped(sp => new HttpClient());

// Load configuration
var config = builder.Configuration.Get<LlmConfiguration>() ?? new LlmConfiguration();
builder.Services.AddSingleton(config);

// Register all LLM providers
builder.Services.AddScoped<Gemini30ProProvider>();
builder.Services.AddScoped<Gemini30FlashProvider>();
builder.Services.AddScoped<Gemini25FlashProvider>();
builder.Services.AddScoped<Gemini15ProProvider>();
builder.Services.AddScoped<Claude35SonnetProvider>();
builder.Services.AddScoped<Gpt4oProvider>();
builder.Services.AddScoped<Gpt4oMiniProvider>();

// Register provider factory and services
builder.Services.AddScoped<LlmProviderFactory>();
builder.Services.AddSingleton<PresetService>();

await builder.Build().RunAsync();
