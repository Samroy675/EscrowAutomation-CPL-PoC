using System.ComponentModel.DataAnnotations;

namespace FNF.EscrowAutomation.CPL.Api.Models
{
    public class ProcessOrderRequest
    {
        [Key]
        public string OrderId { get; set; } = default!;
        [Required]
        public string DocumentPath { get; set; } = default!;
    }
}
