using FNF.EscrowAutomation.CPL.Api.Models;
using FNF.EscrowAutomation.CPL.Application.Interfaces;
using FNF.EscrowAutomation.CPL.Shared.Events;

namespace FNF.EscrowAutomation.CPL.Api.EndPoints
{
    public static class OrderEndpoint
    {
        public static void MapOrderEndPoints(this WebApplication app)
        {
            app.MapPost("/api/orders/process", async (ProcessOrderRequest request,
                IServiceBusPublisher serviceBusPublisher) =>
            {
                var orderCreatedEvent = new OrderCreatedEvent
                {
                    OrderId = request.OrderId,
                    DocumentPath = request.DocumentPath,
                    CreatedAt = DateTime.UtcNow
                };

                await serviceBusPublisher.PublishAsync(orderCreatedEvent, nameof(OrderCreatedEvent));

                return Results.Ok(new
                {
                    Message = "Order event published successfully."
                });
            });
        }
    }
}
