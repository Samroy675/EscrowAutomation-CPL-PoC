using FNF.EscrowAutomation.CPL.Domain.Entities;

namespace FNF.EscrowAutomation.CPL.Domain.Interfaces
{
    public interface IValidationResultRepository
    {
        Task SaveAsync(ValidationResults result);
    }
}
