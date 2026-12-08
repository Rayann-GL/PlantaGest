using System.Reflection;

namespace PlantaGest.Repositories;

public sealed class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items = new();

    public T Add(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id") ?? throw new InvalidOperationException($"{typeof(T).Name} n'a pas de propriété Id.");
        var currentIds = _items.Select(item => (int)(idProperty.GetValue(item) ?? 0));
        idProperty.SetValue(entity, currentIds.DefaultIfEmpty(0).Max() + 1);
        _items.Add(entity);
        return entity;
    }

    public IReadOnlyList<T> GetAll() => _items.ToList();

    public T? GetById(int id)
    {
        var idProperty = typeof(T).GetProperty("Id")!;
        return _items.FirstOrDefault(item => (int)(idProperty.GetValue(item) ?? 0) == id);
    }

    public bool Update(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id")!;
        var id = (int)(idProperty.GetValue(entity) ?? 0);
        var index = _items.FindIndex(item => (int)(idProperty.GetValue(item) ?? 0) == id);
        if (index < 0) return false;
        _items[index] = entity;
        return true;
    }

    public bool Delete(int id)
    {
        var idProperty = typeof(T).GetProperty("Id")!;
        var item = _items.FirstOrDefault(entity => (int)(idProperty.GetValue(entity) ?? 0) == id);
        return item != null && _items.Remove(item);
    }
}
