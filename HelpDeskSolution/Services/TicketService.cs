using HelpDeskSolution.DTOs;
using HelpDeskSolution.Models.Domain.Entities;
using HelpDeskSolution.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HelpDeskSolution.Services
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _uow;

        public TicketService(IUnitOfWork uow) { _uow = uow; }

        public async Task<TicketDto> CreateAsync(TicketDto dto, Guid tenantId)
        {
            var ticket = new Ticket
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Subject = dto.Subject,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow,
                Priority = Enum.TryParse<TicketPriority>(dto.Priority, true, out var p) ? p : TicketPriority.Medium
            };
            await _uow.Tickets.AddAsync(ticket);
            await _uow.SaveChangesAsync();

            dto.Id = ticket.Id;
            dto.CreatedAt = ticket.CreatedAt;
            dto.Status = ticket.Status.ToString();
            return dto;
        }

        public async Task<IEnumerable<TicketDto>> GetForTenantAsync(Guid tenantId)
        {
            return await _uow.Tickets.Query()
                .Where(t => t.TenantId == tenantId)
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TicketDto
                {
                    Id = t.Id,
                    Subject = t.Subject,
                    Description = t.Description,
                    Status = t.Status.ToString(),
                    Priority = t.Priority.ToString(),
                    CreatedAt = t.CreatedAt
                }).ToListAsync();
        }

        public async Task<TicketDto?> GetByIdAsync(Guid id, Guid tenantId)
        {
            var t = await _uow.Tickets.Query().FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId);
            if (t == null) return null;
            return new TicketDto { Id = t.Id, Subject = t.Subject, Description = t.Description, Status = t.Status.ToString(), Priority = t.Priority.ToString(), CreatedAt = t.CreatedAt };
        }

        public async Task<IEnumerable<object>> GetDashboardStatsAsync(Guid tenantId)
        {
            var query = _uow.Tickets.Query().Where(t => t.TenantId == tenantId);
            var total = await query.CountAsync();
            var open = await query.CountAsync(t => t.Status == TicketStatus.Open);
            var resolved = await query.CountAsync(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed);
            return new List<object> { new { Total = total }, new { Open = open }, new { Resolved = resolved } };
        }
    }
}
