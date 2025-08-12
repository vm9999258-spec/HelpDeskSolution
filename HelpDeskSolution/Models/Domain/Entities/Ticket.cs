using System;
using System.Collections.Generic;
namespace HelpDeskSolution.Models.Domain.Entities
{
    public enum TicketStatus { Open, InProgress, Resolved, Closed }
    public enum TicketPriority { Low, Medium, High, Urgent }

    public class Ticket
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public Guid? ClientContactId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;
        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public string? Channel { get; set; }
        public Guid? AssigneeId { get; set; }
        public Guid? QueueId { get; set; }
        public Guid? SlaId { get; set; }
        public string? MetadataJson { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public Tenant? Tenant { get; set; }
        public ICollection<TicketMessage>? Messages { get; set; }
    }
}
