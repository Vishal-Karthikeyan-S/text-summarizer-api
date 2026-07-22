using OpenAI;
using OpenAI.Chat;

namespace TextSummarizerAPI.Services;

public class SummarizerService
{
    private readonly string apiKey;

    public SummarizerService()
    {
        apiKey =
            Environment.GetEnvironmentVariable(
                "OPENAI_API_KEY"
            ) ?? "";

        Console.WriteLine(
            "API KEY LOADED: " +
            (!string.IsNullOrWhiteSpace(apiKey))
        );
    }

    public async Task<string> SummarizeText(
        string inputText)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return "API key missing.";
            }

            var client =
                new OpenAIClient(apiKey);

            var chatClient =
                client.GetChatClient(
                    "gpt-4.1-mini"
                );

            string prompt = $@"
Summarize the following text clearly and concisely.

Rules:
- Keep important information
- Use simple language
- Make it shorter and readable

Text:
{inputText}
";

            var response =
                await chatClient
                .CompleteChatAsync(
                    new UserChatMessage(prompt)
                );

            return response
                .Value
                .Content[0]
                .Text;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());

            return "Error generating summary.";
        }
    }
}