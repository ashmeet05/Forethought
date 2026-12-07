using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

namespace Forethought.Core.Services;

/// <summary>
/// LLM configuration: creates the OpenAI chat client and embedding generator
/// through Microsoft.Extensions.AI, reading settings from configuration
/// (user secrets). Model names can be overridden in configuration.
/// </summary>
public static class AiServiceFactory
{
    public const string DefaultChatModel = "gpt-5.4-mini";
    public const string DefaultEmbeddingModel = "text-embedding-3-small";

    public static string GetConnectionString(IConfiguration config) =>
        config["ConnectionStrings:ForethoughtDb"]
        ?? throw new InvalidOperationException("Missing ConnectionStrings:ForethoughtDb in user secrets.");

    private static OpenAIClient CreateOpenAIClient(IConfiguration config)
    {
        var apiKey = config["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Missing OpenAI:ApiKey in user secrets.");
        return new OpenAIClient(apiKey);
    }

    public static IChatClient CreateChatClient(IConfiguration config) =>
        CreateOpenAIClient(config)
            .GetChatClient(config["OpenAI:ChatModel"] ?? DefaultChatModel)
            .AsIChatClient();

    public static IEmbeddingGenerator<string, Embedding<float>> CreateEmbeddingGenerator(IConfiguration config) =>
        CreateOpenAIClient(config)
            .GetEmbeddingClient(config["OpenAI:EmbeddingModel"] ?? DefaultEmbeddingModel)
            .AsIEmbeddingGenerator();
}
