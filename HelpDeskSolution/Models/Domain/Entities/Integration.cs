namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Integration
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Type { get; set; } = null!; // email/sms/twilio/slack/jira
        public string? ConfigJson { get; set; }
        public string? Status { get; set; }
    }
}
