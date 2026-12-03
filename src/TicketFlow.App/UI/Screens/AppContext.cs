using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Services;
using TicketFlow.App.Storage;

namespace TicketFlow.App.UI.Screens;

public class AppContext
{
    public DataContext Data { get; }
    public AuthService Auth { get; }
    public UserService Users { get; }
    public TicketService Tickets { get; }
    public CommentService Comments { get; }
    public ReportService Reports { get; }
    public User? CurrentUser { get; set; }

    public AppContext(DataContext data)
    {
        Data = data;
        Auth = new AuthService(data);
        Users = new UserService(data);
        Tickets = new TicketService(data);
        Comments = new CommentService(data);
        Reports = new ReportService(data);
    }
}
