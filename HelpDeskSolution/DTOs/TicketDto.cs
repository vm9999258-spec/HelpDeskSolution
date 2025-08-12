using System.ComponentModel.DataAnnotations;

namespace HelpDeskSolution.DTOs
{
    public class TicketDto
    {
        public Guid Id { get; set; }
        public string Subject { get; set; } = null!;
        public string Description { get; set; } = null!;
        [Required]
        public string Status { get; set; } = "Open";
        public string Priority { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
