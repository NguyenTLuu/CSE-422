namespace FitnessCenterLibrary.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);

    T? GetById(int id);

    IReadOnlyList<T> GetAll();

    bool Remove(int id);
}