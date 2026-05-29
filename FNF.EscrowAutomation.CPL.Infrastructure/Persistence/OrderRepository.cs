using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FNF.EscrowAutomation.CPL.Infrastructure.Persistence
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _dbContext;
        public OrderRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Order?> GetByOrderIdAsync(string orderId)
        {
            return await _dbContext.Orders.FirstOrDefaultAsync(x => x.OrderId == orderId);
        }

        public async Task UpdateAsync(Order order)
        {
            _dbContext.Orders.Update(order);
            await _dbContext.SaveChangesAsync();
        }
    }
}
