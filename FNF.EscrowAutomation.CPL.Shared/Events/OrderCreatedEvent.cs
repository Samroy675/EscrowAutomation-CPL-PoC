namespace FNF.EscrowAutomation.CPL.Shared.Events
{
    public class OrderCreatedEvent
    {
        public string OrderId { get; set; } = default!;
        public string DocumentPath { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
    }
}
