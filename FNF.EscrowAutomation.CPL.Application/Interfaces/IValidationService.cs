using FNF.EscrowAutomation.CPL.Application.DTOs;

namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IValidationService
    {
        Task<ValidationResultDto> ValidateOrderAsync(string orderId, string extractedJson);
    }
}
