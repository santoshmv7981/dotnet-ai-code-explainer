namespace AiAssistant.Api.Services
{
    public interface IAIService
    {
        Task<string> ExplainCodeAsync(string code, string language);
    }
}
