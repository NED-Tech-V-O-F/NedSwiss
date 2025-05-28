using Microsoft.Extensions.Configuration;
using NedSwiss.Core.Interfaces;
using OpenAI; // From OpenAI-DotNet
using OpenAI.Chat; // From OpenAI-DotNet
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json; // Add this for JsonElement access

namespace NedSwiss.EF.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly OpenAIClient _openAIClient;
        private readonly string _defaultModel = "gpt-4-turbo";

        public OpenAIService(IConfiguration configuration)
        {
            var apiKey = configuration["OpenAI:ApiKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new ArgumentNullException(nameof(apiKey), "OpenAI API key is not configured in OpenAI:ApiKey.");
            }
            _openAIClient = new OpenAIClient(apiKey);
        }

        public async Task<string> GetChatCompletionAsync(string systemPrompt, string userQuestion)
        {
            if (string.IsNullOrEmpty(userQuestion))
            {
                return "Please provide a question.";
            }

            var messages = new List<Message>
            {
                new Message(Role.System, systemPrompt),
                new Message(Role.User, userQuestion)
            };

            try
            {
                var chatRequest = new ChatRequest(messages, model: _defaultModel, temperature: 0.7, maxTokens: 1000);
                var result = await _openAIClient.ChatEndpoint.GetCompletionAsync(chatRequest);

                // --- CORRECTED PART ---
                var messageContentElement = result.FirstChoice.Message.Content;

                if (messageContentElement is JsonElement jsonElement && jsonElement.ValueKind == JsonValueKind.String)
                {
                    return jsonElement.GetString()?.Trim();
                }
                // If it's already a string (some versions/paths might do this), this will handle it too
                else if (messageContentElement is string stringContent)
                {
                    return stringContent.Trim();
                }
                else if (messageContentElement == null)
                {
                    Console.WriteLine("OpenAI API returned null content for the message.");
                    return null; // Or an empty string, or an error message
                }
                else
                {
                    // Log the unexpected type
                    Console.WriteLine($"OpenAI API returned unexpected content type: {messageContentElement.GetType()}");
                    // Try to convert to string as a fallback, though this might fail or give "[Object object]"
                    return messageContentElement.ToString()?.Trim();
                }
                // --- END OF CORRECTION ---
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OpenAI API Error: {ex.ToString()}"); // Log the full exception
                return "Sorry, I encountered an error while trying to get a response from the AI. Please try again later.";
            }
        }
    }
}