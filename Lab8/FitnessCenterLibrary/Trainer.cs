namespace FitnessCenterLibrary;

public class Trainer : Person
{
    public string Specialty { get; private set; }

    public Trainer(int id, string name, string specialty)
        : base(id, name)
    {
        if (string.IsNullOrWhiteSpace(specialty))
            throw new ArgumentException("Invalid specialty.");

        Specialty = specialty;
    }

    public override string GetRole()
    {
        return "Trainer";
    }
}