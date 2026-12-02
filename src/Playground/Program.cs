using Microsoft.Extensions.AI;
using OllamaSharp;

IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434/"), "qwen3:4b");

List<ChatMessage> chatHistory = new List<ChatMessage>();

var systemMessage = "Dear Finance Team, this letter confirms that " +
    "the service contract between Al-Amal Trading and Nova Systems will be renewed on 1 " +
    "January 2027 for one more year. The new annual fee is 18,000 JOD, paid in four quarterly payments. Nova Systems will provide 24/7 " +
    "support and two on-site visits per month. Either party may cancel the contract with 60 days' written notice. Please review the attached terms and send your approval " +
    "before 15 December 2026.";


chatHistory.Add(new ChatMessage(ChatRole.System, "Summarize the user's text in exactly 3 short lines. /no_think"));
chatHistory.Add(new ChatMessage(ChatRole.User, systemMessage));

var chatoptions = new ChatOptions
{
    Temperature = 0f,

};  

var response = await client.GetResponseAsync(chatHistory,chatoptions);
Console.WriteLine(response.Text);
Console.WriteLine($"{response.Usage?.OutputTokenCount} tokens used.");
Console.WriteLine($"{response.Usage?.InputTokenCount} tokens used.");