namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IAzureOpenAiService
    {
        Task<string> ExtractStructuredDataAsync(string extractedText);
    }
}
