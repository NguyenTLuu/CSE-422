using FitnessCenterLibrary.Repositories;

namespace FitnessCenterLibrary;

public abstract class Person : IEntity
{
    public int Id { get; }
    public string Name { get; private set; }

    protected Person(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid name.");

        Id = id;
        Name = name;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid name.");

        Name = name.Trim();
    }

    public abstract string GetRole();
}