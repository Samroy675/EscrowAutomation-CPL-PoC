using FNF.EscrowAutomation.CPL.Domain.Entities;
using FNF.EscrowAutomation.CPL.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Persistence
{
    public class ValidationResultRepository : IValidationResultRepository
    {
        private readonly AppDbContext _context;
        public ValidationResultRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(ValidationResult result)
        {
            if (_context.ExtractedDocuments != null)
            {
                await _context.ValidationResults.AddAsync(result);
                await _context.SaveChangesAsync();
            }
        }
    }
}
