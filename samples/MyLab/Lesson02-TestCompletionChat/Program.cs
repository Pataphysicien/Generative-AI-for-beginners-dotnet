using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient chatClient = new OllamaApiClient(new Uri("http://localhost:11434/"), "phi3:mini");

// Start the conversation with context for the AI model
List<ChatMessage> chatHistory = new()
{
    new ChatMessage(
        ChatRole.System,
        "You are a helpful assistant that provides concise answers to user questions."
    ),
};

List<ChatResponseUpdate> chatResponseUpdates = new List<ChatResponseUpdate>();
while (true)
{
    // Get user prompt and add to chat history
    Console.WriteLine("Your prompt:");
    var userPrompt = Console.ReadLine();
    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    // Stream the AI response and add to chat history
    Console.WriteLine("AI Response:");
    chatResponseUpdates.Clear();
    await foreach (var responseUpdate in chatClient.GetStreamingResponseAsync(chatHistory))
    {
        Console.Write(responseUpdate.Text);
        chatResponseUpdates.Add(responseUpdate);
    }
    chatHistory.AddMessages(chatResponseUpdates);
    Console.WriteLine();
}
