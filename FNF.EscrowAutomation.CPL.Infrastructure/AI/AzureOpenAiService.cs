using Azure;
using Azure.AI.OpenAI;

using Microsoft.Extensions.Options;

using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Shared.Configurations;

namespace FNF.EscrowAutomation.CPL.Infrastructure.AI;

public class AzureOpenAiService : IAzureOpenAiService
{
    private readonly AzureSettings _azureSettings;

    public AzureOpenAiService(
        IOptions<AzureSettings> azureSettings)
    {
        _azureSettings = azureSettings.Value;
    }

    public async Task<string> ExtractStructuredDataAsync(
        string extractedText)
    {
        var client = new AzureOpenAIClient(
            new Uri(_azureSettings.OpenAiEndpoint),
            new AzureKeyCredential(_azureSettings.OpenAiKey));

        var chatClient =
            client.GetChatClient(
                _azureSettings.OpenAiDeploymentName);

        var prompt = await File.ReadAllTextAsync(
            "Prompts/StructuredExtractionPrompt.md");

        var finalPrompt = $"""
            {prompt}

            DOCUMENT TEXT:
            {extractedText}
            """;

        var response =
            await chatClient.CompleteChatAsync(
                finalPrompt);

        return response.Value.Content[0].Text;
    }
}