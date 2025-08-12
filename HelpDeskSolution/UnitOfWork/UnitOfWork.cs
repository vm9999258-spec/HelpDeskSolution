using HelpDeskSolution.Data;
using HelpDeskSolution.Models.Domain.Entities;
using HelpDeskSolution.Repositories;

namespace HelpDeskSolution.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        private IRepository<Tenant>? _tenants;
        private IRepository<User>? _users;
        private IRepository<Ticket>? _tickets;
        private IRepository<TicketMessage>? _ticketMessages;
        private IRepository<Client>? _clients;

        public UnitOfWork(AppDbContext db) { _db = db; }

        public IRepository<Tenant> Tenants => _tenants ??= new Repository<Tenant>(_db);
        public IRepository<User> Users => _users ??= new Repository<User>(_db);
        public IRepository<Ticket> Tickets => _tickets ??= new Repository<Ticket>(_db);
        public IRepository<TicketMessage> TicketMessages => _ticketMessages ??= new Repository<TicketMessage>(_db);
        public IRepository<Client> Clients => _clients ??= new Repository<Client>(_db);

        public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
    }
}
