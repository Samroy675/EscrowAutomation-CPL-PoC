namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IDocumentIntelligenceService
    {
        Task<string> ExtractTextAsync(string filePath);
    }
}
