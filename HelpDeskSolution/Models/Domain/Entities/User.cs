namespace HelpDeskSolution.Models.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Email { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Phone { get; set; }
        public string HashedPassword { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public DateTime? LastLogin { get; set; }
        public Guid? ProfileId { get; set; }

        // Navigation
        public Tenant? Tenant { get; set; }
    }
}
