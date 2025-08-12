using System.Collections.Generic;
namespace HelpDeskSolution.Models.Domain.Entities
{
    public class Client
    {
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string OrgName { get; set; } = null!;
        public string? Address { get; set; }
        public string? Industry { get; set; }

        public ICollection<ClientContact>? Contacts { get; set; }
    }

    public class ClientContact
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public string? ExternalId { get; set; }

        public Client? Client { get; set; }
    }
}
