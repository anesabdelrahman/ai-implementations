using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

string openAICompletionModeName = "gpt-3.5-turbo";
var kernel = Kernel.CreateBuilder()
.AddOpenAIChatCompletion(openAICompletionModeName, Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "")
.Build();

var chatService = kernel.GetRequiredService<IChatCompletionService>();

ChatHistory chatHistory = [];

while (true)
{
    Console.Write("Q: ");
    chatHistory.AddUserMessage(Console.ReadLine()!);
    var response = await chatService.GetChatMessageContentAsync(chatHistory);
    Console.WriteLine($"A: {response}");
    chatHistory.Add(response);
    Console.WriteLine(await kernel.InvokePromptAsync(Console.ReadLine()!));   
}

