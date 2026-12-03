using System.Text.Json;
using System.Text.Json.Serialization;
using TicketFlow.App.Domain.Entities;

namespace TicketFlow.App.Storage;

public class JsonRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly string _filePath;
    private readonly List<T> _items;
    private static readonly JsonSerializerOptions JsonOptions = CreateOptions();

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
        _items = Load();
    }

    public void Add(T entity)
    {
        _items.Add(entity);
        Save();
    }

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public T? GetById(Guid id) => _items.FirstOrDefault(x => x.Id == id);

    public void Update(T entity)
    {
        var index = _items.FindIndex(x => x.Id == entity.Id);
        if (index < 0)
        {
            throw new InvalidOperationException($"Entity {typeof(T).Name} with Id={entity.Id} not found.");
        }
        _items[index] = entity;
        Save();
    }

    public bool Delete(Guid id)
    {
        var removed = _items.RemoveAll(x => x.Id == id) > 0;
        if (removed) Save();
        return removed;
    }

    public void Save()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(_items, JsonOptions);
        File.WriteAllText(_filePath, json);
    }

    private List<T> Load()
    {
        if (!File.Exists(_filePath)) return new List<T>();

        try
        {
            var json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return new List<T>();
            var data = JsonSerializer.Deserialize<List<T>>(json, JsonOptions);
            return data ?? new List<T>();
        }
        catch (JsonException)
        {
            return new List<T>();
        }
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            IncludeFields = false
        };
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }
}
