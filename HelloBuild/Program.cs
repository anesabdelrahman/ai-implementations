using Microsoft.SemanticKernel;

string openAICompletionModeName = "gpt-3.5-turbo";
var kernel = Kernel.CreateBuilder()
.AddOpenAIChatCompletion(openAICompletionModeName, Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "")
.Build();


while (true)
{
    Console.Write("Q: ");
    Console.WriteLine(await kernel.InvokePromptAsync(Console.ReadLine()!));   
}

