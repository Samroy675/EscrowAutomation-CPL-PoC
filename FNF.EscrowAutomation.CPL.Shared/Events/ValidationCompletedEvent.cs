namespace FNF.EscrowAutomation.CPL.Shared.Events
{
    public class ValidationCompletedEvent
    {
        public string OrderId { get; set; } = string.Empty;
        public bool IsValid { get; set; }
    }
}
