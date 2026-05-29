using FNF.EscrowAutomation.CPL.Domain.Entities;

namespace FNF.EscrowAutomation.CPL.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByOrderIdAsync(string orderId);
        Task UpdateAsync(Order order);
    }
}
