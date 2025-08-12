namespace HelpDeskSolution.Models.Domain.Entities
{
    public class SlaPolicy
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; } = null!;
        public int FirstResponseSeconds { get; set; }
        public int ResolutionSeconds { get; set; }
        public string? BusinessHoursJson { get; set; }
    }
}
