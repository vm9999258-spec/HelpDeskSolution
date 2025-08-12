namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Role
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; } = null!; // Admin, Agent, Client, Supervisor
        public string? PermissionsJson { get; set; }
    }
}
