using TicketFlow.App.Domain.Entities;

namespace TicketFlow.App.Storage;

public class DataContext
{
    public IRepository<User> Users { get; }
    public IRepository<Ticket> Tickets { get; }
    public IRepository<Comment> Comments { get; }
    public string DataDirectory { get; }

    public DataContext(string dataDirectory)
    {
        DataDirectory = dataDirectory;
        if (!Directory.Exists(dataDirectory))
        {
            Directory.CreateDirectory(dataDirectory);
        }

        Users = new JsonRepository<User>(Path.Combine(dataDirectory, "users.json"));
        Tickets = new JsonRepository<Ticket>(Path.Combine(dataDirectory, "tickets.json"));
        Comments = new JsonRepository<Comment>(Path.Combine(dataDirectory, "comments.json"));
    }

    public int NextTicketNumber()
    {
        var all = Tickets.GetAll();
        return all.Count == 0 ? 1 : all.Max(t => t.Number) + 1;
    }
}
