using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TechDesk.Data;
using TechDesk.Models;
using TechDesk.ViewModels;

namespace TechDesk.Controllers;

public class HomeController : Controller
{
    private readonly TechDeskDbContext _context;

    public HomeController(TechDeskDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = new DashboardViewModel 
        {
            TotalTickets = await _context.Tickets
                .AsNoTracking()
                .CountAsync(),   // database not c#
            OpenTickets = await _context.Tickets
                .AsNoTracking() //Dashboard 只是展示数据，不修改 Ticket，所以使用
                .CountAsync(ticket => ticket.Status == TicketStatus.Open),
            InProgressTickets = await _context.Tickets
                .AsNoTracking()
                .CountAsync(ticket => ticket.Status == TicketStatus.InProgress),
            ResolvedTickets = await _context.Tickets
                .AsNoTracking()
                .CountAsync(ticket => ticket.Status == TicketStatus.Resolved || ticket.Status == TicketStatus.Closed),
            RecentTickets = await _context.Tickets
                .AsNoTracking()
                .OrderByDescending(ticket => ticket.CreatedAt)
                .Take(5)
                .Select(ticket => new RecentTicketViewModel
                {
                    TicketId = ticket.TicketId,
                    Title = ticket.Title,
                    Status = ticket.Status,
                    Priority = ticket.Priority,
                    CreatedAt = ticket.CreatedAt
                })//它只取 Dashboard 需要的字段，而不是加载完整 Ticket entity。因此不需要 Include()
                .ToListAsync()
        };

        return View(dashboard);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
