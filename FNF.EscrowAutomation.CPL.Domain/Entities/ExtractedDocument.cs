namespace FNF.EscrowAutomation.CPL.Domain.Entities
{
    public class ExtractedDocument
    {
        public int Id { get; set; }
        public string OrderId { get; set; } = string.Empty;
        public string ExtractedJson { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
