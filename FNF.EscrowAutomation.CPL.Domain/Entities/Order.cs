using System.ComponentModel.DataAnnotations;

namespace FNF.EscrowAutomation.CPL.Domain.Entities
{
    public class Order
    {
        [Key]
        public string OrderId { get; set; } = default!;
        [Required]
        public string DocumentPath { get; set; } = default!;
        public string ValidationStatus { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
