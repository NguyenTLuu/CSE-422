using FitnessCenterLibrary.Repositories;

namespace FitnessCenterLibrary.Services;

public class FitnessClassService : IFitnessClassService
{
    private readonly IRepository<FitnessClass> _repository;
    private readonly IRepository<Member> _memberRepository;

    public FitnessClassService(
        IRepository<FitnessClass> repository,
        IRepository<Member>? memberRepository = null)
    {
        _repository = repository;

        _memberRepository = memberRepository
            ?? new GenericRepository<Member>();
    }

    public IReadOnlyList<FitnessClass> GetAllClasses()
    {
        Console.WriteLine(
            "Fetching classes from repository...");

        return _repository.GetAll();
    }

    public FitnessClass? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public IReadOnlyList<FitnessClass> Filter(
        int? trainerId,
        DateTime? date)
    {
        IEnumerable<FitnessClass> classes =
            _repository.GetAll();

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
        _repository.Add(fitnessClass);
    }

    public void Update(
        int id,
        string name,
        Trainer trainer,
        int capacity,
        DateTime startTime,
        DateTime endTime)
    {
        FitnessClass fitnessClass = GetRequiredClass(id);

        fitnessClass.UpdateDetails(
            name,
            trainer,
            capacity,
            startTime,
            endTime);
    }

    public void Delete(int id)
    {
        FitnessClass fitnessClass = GetRequiredClass(id);

        fitnessClass.Cancel();

        _repository.Remove(id);
    }

    public void BookClass(int classId, int memberId)
    {
        FitnessClass fitnessClass =
            GetRequiredClass(classId);

        Member member =
            _memberRepository.GetById(memberId)
            ?? throw new InvalidOperationException(
                "Member not found.");

        if (fitnessClass.StartTime <= DateTime.Now)
            throw new InvalidOperationException(
                "Class has already started.");

        fitnessClass.Book(member);
    }

    public void CancelClass(int classId)
    {
        FitnessClass fitnessClass =
            GetRequiredClass(classId);

        fitnessClass.Cancel();
    }

    private FitnessClass GetRequiredClass(int id)
    {
        return _repository.GetById(id)
            ?? throw new InvalidOperationException(
                "Class not found.");
    }
}