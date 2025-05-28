namespace NedSwiss.Core.Interfaces
{
    public interface IOpenAIService
    {
        Task<string> GetChatCompletionAsync(string systemPrompt, string userQuestion);
    }
}
