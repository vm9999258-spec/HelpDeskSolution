using HelpDeskSolution.DTOs;
using HelpDeskSolution.HUb;
using HelpDeskSolution.Models.Domain.Entities;
using HelpDeskSolution.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HelpDeskSolution.Controllers
{
    [Route("tickets")]
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;
        private readonly IHubContext<TicketHub> _hub;

        // In production, tenant comes from subdomain or user claims
        private static readonly Guid DemoTenantId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        public TicketController(ITicketService ticketService, IHubContext<TicketHub> hub)
        {
            _ticketService = ticketService;
            _hub = hub;
        }

        [HttpGet("/")]
        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketService.GetForTenantAsync(DemoTenantId);
            return View(tickets);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromForm] TicketDto dto)
        {
           
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _ticketService.CreateAsync(dto, DemoTenantId); 
            await _hub.Clients.Group($"tenant_{DemoTenantId}").SendAsync("NewTicket", created);
            return RedirectToAction("Index");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var t = await _ticketService.GetByIdAsync(id, DemoTenantId);
            if (t == null) return NotFound();
            return View(t);
        }
    }
}
