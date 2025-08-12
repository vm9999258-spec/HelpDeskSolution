namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Queue
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; } = null!;
        public string? RoutingRulesJson { get; set; }
        public string? OwnersJson { get; set; }
    }
}
