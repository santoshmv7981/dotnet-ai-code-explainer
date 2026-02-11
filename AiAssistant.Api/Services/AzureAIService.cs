using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AiAssistant.Api.Services
{
    public class AzureAIService : IAIService
    {
        private readonly IChatCompletionService _chatService;
        private readonly ILogger<AzureAIService> _logger;

        public AzureAIService(IConfiguration configuration)
        {
            var builder = Kernel.CreateBuilder();

            builder.AddAzureOpenAIChatCompletion(
                deploymentName: configuration["AzureOpenAI:DeploymentName"],
                endpoint: configuration["AzureOpenAI:Endpoint"],
                apiKey: configuration["AzureOpenAI:ApiKey"]
            );

            var kernel = builder.Build();
            _chatService = kernel.GetRequiredService<IChatCompletionService>();
        }

        public async Task<string> ExplainCodeAsync(string code, string language)
        {
            _logger.LogInformation("Code explanation requested for language {Language}", language);
            var chatHistory = new ChatHistory();

            chatHistory.AddSystemMessage($@"
You are a senior {language} architect.
Explain the provided code clearly in structured format:

1. Purpose
2. How it works
3. Improvements
4. Security concerns
5. Performance notes
");

            chatHistory.AddUserMessage(code);

            var result = await _chatService.GetChatMessageContentAsync(chatHistory);

            return result.Content ?? "No response generated.";
        }
        public AzureAIService(IConfiguration configuration, ILogger<AzureAIService> logger)
        {
            _logger = logger;

            var builder = Kernel.CreateBuilder();

            builder.AddAzureOpenAIChatCompletion(
                deploymentName: configuration["AzureOpenAI:DeploymentName"],
                endpoint: configuration["AzureOpenAI:Endpoint"],
                apiKey: configuration["AzureOpenAI:ApiKey"]
            );

            var kernel = builder.Build();
            _chatService = kernel.GetRequiredService<IChatCompletionService>();
        }

    }
}
