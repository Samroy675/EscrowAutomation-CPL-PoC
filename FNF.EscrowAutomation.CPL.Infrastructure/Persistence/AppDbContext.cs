using FNF.EscrowAutomation.CPL.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<ExtractedDocument> ExtractedDocuments => Set<ExtractedDocument>();
    }
}
