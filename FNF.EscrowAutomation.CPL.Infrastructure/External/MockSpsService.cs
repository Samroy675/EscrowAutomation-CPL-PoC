using FNF.EscrowAutomation.CPL.Application.DTOs;
using FNF.EscrowAutomation.CPL.Application.Interfaces;

namespace FNF.EscrowAutomation.CPL.Infrastructure.External
{
    public class MockSpsService : IMockSpsService
    {
        public Task<OrderValidationDto> GetOrderDetailsAsync(string orderId)
        {
            return Task.FromResult(new OrderValidationDto
            {
                EscrowReferenceNumber = "ESC-REF-2024-NY-00583",
                BeneficiaryName = "Silverstone Realty Holdings Inc.",
                EscrowAmount = "USD 1,250,000.00"
            });
        }
    }
}
