namespace FitnessCenterLibrary.Repositories;

public class GenericRepository<T> : IRepository<T>
    where T : class, IEntity
{
    private readonly List<T> _items = new();

    public void Add(T entity)
    {
        if (entity == null)
            throw new ArgumentNullException(nameof(entity));

        if (_items.Any(item => item.Id == entity.Id))
            throw new ArgumentException("ID already exists.");

        _items.Add(entity);
    }

    public T? GetById(int id)
    {
        return _items.FirstOrDefault(item => item.Id == id);
    }

    public IReadOnlyList<T> GetAll()
    {
        return _items.AsReadOnly();
    }

    public bool Remove(int id)
    {
        T? entity = GetById(id);

        if (entity == null)
            return false;

        return _items.Remove(entity);
    }
}