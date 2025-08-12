using HelpDeskSolution.Models.Domain.Entities;
using HelpDeskSolution.Repositories;

namespace HelpDeskSolution.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Tenant> Tenants { get; }
        IRepository<User> Users { get; }
        IRepository<Ticket> Tickets { get; }
        IRepository<TicketMessage> TicketMessages { get; }
        IRepository<Client> Clients { get; }
        Task<int> SaveChangesAsync();
    }
}
