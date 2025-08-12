using HelpDeskSolution.DTOs;

namespace HelpDeskSolution.Services
{

    public interface ITicketService
    {
        Task<TicketDto> CreateAsync(TicketDto dto, Guid tenantId);
        Task<IEnumerable<TicketDto>> GetForTenantAsync(Guid tenantId);
        Task<TicketDto?> GetByIdAsync(Guid id, Guid tenantId);
        Task<IEnumerable<object>> GetDashboardStatsAsync(Guid tenantId);
    }
}