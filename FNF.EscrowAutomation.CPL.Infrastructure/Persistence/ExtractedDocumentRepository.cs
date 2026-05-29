using FNF.EscrowAutomation.CPL.Domain.Entities;
using FNF.EscrowAutomation.CPL.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Persistence
{
    public class ExtractedDocumentRepository : IExtractedDocumentRepository
    {
        private readonly AppDbContext _context;
        public ExtractedDocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ExtractedDocument?> GetByOrderIdAsync(string orderId)
        {
            return await _context.ExtractedDocuments.FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task SaveAsync(ExtractedDocument document)
        {
            if (_context.ExtractedDocuments != null)
            {
                await _context.ExtractedDocuments.AddAsync(document);
                await _context.SaveChangesAsync();
            }
        }
    }
}
