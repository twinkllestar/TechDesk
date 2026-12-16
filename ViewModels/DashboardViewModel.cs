using TechDesk.Models;

namespace TechDesk.ViewModels;

public class DashboardViewModel//DashboardViewModel 是整个 Dashboard 的页面数据容器
                                //它把 Controller 需要传给 View 的多个数据集中起来
{
    public int TotalTickets { get; set; }

    public int OpenTickets { get; set; }

    public int InProgressTickets { get; set; }

    public int ResolvedTickets { get; set; }

    public List<RecentTicketViewModel> RecentTickets { get; set; } = new();
}

public class RecentTicketViewModel
{
    public int TicketId { get; set; }

    public required string Title { get; set; } //使用 required 是 C# 的一种编译期约束，提醒创建对象时必须初始化 Title。
                                            //它不是数据库的 required constraint，也不是运行时自动验证用户输入。

    public TicketStatus Status { get; set; }

    public TicketPriority Priority { get; set; }

    public DateTime CreatedAt { get; set; }
}
