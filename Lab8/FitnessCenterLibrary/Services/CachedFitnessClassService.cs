namespace FitnessCenterLibrary.Services;

public class CachedFitnessClassService : IFitnessClassService
{
    private readonly IFitnessClassService _service;

    private IReadOnlyList<FitnessClass>? _cache;

    public CachedFitnessClassService(
        IFitnessClassService service)
    {
        _service = service;
    }

    public IReadOnlyList<FitnessClass> GetAllClasses()
    {
        if (_cache != null)
        {
            Console.WriteLine("Cache hit.");

            return _cache;
        }

        Console.WriteLine("Cache miss.");

        _cache = _service.GetAllClasses()
            .ToList()
            .AsReadOnly();

        return _cache;
    }

    public FitnessClass? GetById(int id)
    {
        return _service.GetById(id);
    }

    public IReadOnlyList<FitnessClass> Filter(
        int? trainerId,
        DateTime? date)
    {
        IEnumerable<FitnessClass> classes =
            GetAllClasses();

        if (trainerId.HasValue)
        {
            classes = classes.Where(c =>
                c.Trainer.Id == trainerId.Value);
        }

        if (date.HasValue)
        {
            classes = classes.Where(c =>
                c.StartTime.Date == date.Value.Date);
        }

        return classes.ToList();
    }

    public void Add(FitnessClass fitnessClass)
    {
        _service.Add(fitnessClass);

        ClearCache();
    }

    public void Update(
        int id,
        string name,
        Trainer trainer,
        int capacity,
        DateTime startTime,
        DateTime endTime)
    {
        _service.Update(
            id,
            name,
            trainer,
            capacity,
            startTime,
            endTime);

        ClearCache();
    }

    public void Delete(int id)
    {
        _service.Delete(id);

        ClearCache();
    }

    public void BookClass(int classId, int memberId)
    {
        _service.BookClass(classId, memberId);

        ClearCache();
    }

    public void CancelClass(int classId)
    {
        _service.CancelClass(classId);

        ClearCache();
    }

    public void ClearCache()
    {
        _cache = null;

        Console.WriteLine("Cache cleared.");
    }
}