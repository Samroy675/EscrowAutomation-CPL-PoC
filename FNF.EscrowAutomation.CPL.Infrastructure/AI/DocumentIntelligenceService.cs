using Azure;
using Azure.AI.DocumentIntelligence;
using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Shared.Configurations;
using Microsoft.Extensions.Options;

namespace FNF.EscrowAutomation.CPL.Infrastructure.AI
{
    public class DocumentIntelligenceService : IDocumentIntelligenceService
    {
        private readonly AzureSettings _azureSettings;

        public DocumentIntelligenceService(IOptions<AzureSettings> azureSettings)
        {
            _azureSettings = azureSettings.Value;
        }

        public async Task<string> ExtractTextAsync(string filePath)
        {
            var client = new DocumentIntelligenceClient(new Uri(_azureSettings.DocumentIntelligenceEndpoint), new AzureKeyCredential(_azureSettings.DocumentIntelligenceKey));

            using var stream = File.OpenRead(filePath);

            var operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-read", BinaryData.FromStream(stream));

            var result = operation.Value;

            var extractedText = string.Empty;

            foreach(var page in result.Pages)
            {
                foreach (var line in page.Lines)
                {
                    extractedText += line.Content + Environment.NewLine;
                }
            }

            return extractedText;
        }
    }
}
