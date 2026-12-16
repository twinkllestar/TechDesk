using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechDesk.Data;

namespace TechDesk.Controllers;

public class TicketsController : Controller //inherit some functions from asp core mvc controller, e.g. view() 
{
    private readonly TechDeskDbContext _context; //field, object to access database

//Constructor 的特点：- 名字必须和 Class 名字一致。
                    //- 没有返回类型，连 void 都不写。
                    //- 创建对象时执行, 通过DI 创建
   //constructor, execute when the controller is created,
   //receive a param-TechDeskDbContext from DI and assign it to the field _context
    public TicketsController(TechDeskDbContext context)
    {   
        _context = context;
    }

    // IActionResult 是 ASP.NET Core MVC 里的一个接口，意思是"任何一个 action 方法执行完之后，要返回给浏览器的结果"
    // e.g. 返回一个网页（HTML 视图），重定向到另一个页面， 回 404 找不到， 返回 JSON 数据
    // return a uncompleted Task, when its ocmpleted, will return a IActionResult.
    public async Task<IActionResult> Index()
    {
        var tickets = await _context.Tickets // a DbSet<Ticket> object, represents the Tickets table in the database
            .Include(ticket => ticket.Employee) //查询 Ticket 的同时，也加载它关联的 Employee 数据。
            .Include(ticket => ticket.AssignedTechnician)
            .OrderByDescending(ticket => ticket.CreatedAt)
            .ToListAsync();// 执行查询，database reading is I/O, so await can avoid blocking the thread, let other requests to be processed.
        return View(tickets);// 它创建一个 MVC View Result，并将 tickets 作为 Model 数据交给 View Rendering 系统。
        // deaultly looking for Views/Tickets/Index.cshtml
    }

    public async Task<IActionResult> Details(int? id)// id could be int or null
    {
        if (id is null)
        {
            return NotFound();
        }

        var ticket = await _context.Tickets
            .AsNoTracking()
            .Include(ticket => ticket.Employee)
            .Include(ticket => ticket.Asset)
            .Include(ticket => ticket.AssignedTechnician)
            .FirstOrDefaultAsync(ticket => ticket.TicketId == id);

        if (ticket is null)
        {
            return NotFound();
        }

        return View(ticket);
    }
}
