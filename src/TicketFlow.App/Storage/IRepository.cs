using TicketFlow.App.Domain.Entities;

namespace TicketFlow.App.Storage;

public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);
    IReadOnlyList<T> GetAll();
    T? GetById(Guid id);
    void Update(T entity);
    bool Delete(Guid id);
    void Save();
}
