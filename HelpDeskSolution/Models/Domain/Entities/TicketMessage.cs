namespace HelpDeskSolution.Models.Domain.Entities
{
    public class TicketMessage
    {
        public Guid Id { get; set; }
        public Guid TicketId { get; set; }
        public Guid? AuthorId { get; set; }
        public string Body { get; set; } = null!;
        public string? ChannelReference { get; set; }
        public string Direction { get; set; } = "Inbound"; // Inbound/Outbound
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Ticket? Ticket { get; set; }
    }
}
