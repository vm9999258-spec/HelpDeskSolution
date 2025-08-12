using System.Collections.Generic;
namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Domain { get; set; } = null!;
        public Guid? PlanId { get; set; }
        public string? ConfigJson { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Active";

        public ICollection<User>? Users { get; set; }
        public ICollection<Ticket>? Tickets { get; set; }
    }
}
