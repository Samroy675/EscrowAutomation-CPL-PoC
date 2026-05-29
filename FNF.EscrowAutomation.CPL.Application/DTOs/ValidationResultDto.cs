namespace FNF.EscrowAutomation.CPL.Application.DTOs
{
    public class ValidationResultDto
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = [];
    }
}
