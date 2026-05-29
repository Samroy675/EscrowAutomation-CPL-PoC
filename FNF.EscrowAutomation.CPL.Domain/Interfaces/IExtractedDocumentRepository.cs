using FNF.EscrowAutomation.CPL.Domain.Entities;

namespace FNF.EscrowAutomation.CPL.Domain.Interfaces
{
    public interface IExtractedDocumentRepository
    {
        Task SaveAsync(ExtractedDocument document);
        Task<ExtractedDocument?> GetByOrderIdAsync(string orderId);
    }
}
