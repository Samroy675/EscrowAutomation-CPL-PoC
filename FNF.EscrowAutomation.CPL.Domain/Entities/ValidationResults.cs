namespace FNF.EscrowAutomation.CPL.Domain.Entities
{
    public class ValidationResults
    {
        public int Id { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public bool IsValid { get; set; }
        public string ValidationDetails { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
