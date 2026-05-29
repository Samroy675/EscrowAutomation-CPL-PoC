namespace FNF.EscrowAutomation.CPL.Shared.Models
{
    public class ServiceBusEnvelope
    {
        public string EventType { get; set; } = default!;
        public string CorrelationId { get; set; } = default!;
        public object Payload { get; set; } = default!;

    }
}
