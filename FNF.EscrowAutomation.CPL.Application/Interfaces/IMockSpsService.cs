using FNF.EscrowAutomation.CPL.Application.DTOs;

namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IMockSpsService
    {
        Task<OrderValidationDto> GetOrderDetailsAsync(string orderId);
    }
}
