using HelpDeskSolution.Models.Domain.Entities;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace HelpDeskSolution.HUb
{
    public class TicketHub : Hub
    {
        public async Task JoinTenantGroup(string tenantId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant_{tenantId}");
        }

        public async Task LeaveTenantGroup(string tenantId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"tenant_{tenantId}");
        }

        public async Task NotifyNewTicket(string tenantId, object ticket)
        {
            await Clients.Group($"tenant_{tenantId}").SendAsync("NewTicket", ticket);
        }
    }
}
