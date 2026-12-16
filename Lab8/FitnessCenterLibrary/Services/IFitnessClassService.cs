namespace FitnessCenterLibrary.Services;

public interface IFitnessClassService
{
    IReadOnlyList<FitnessClass> GetAllClasses();

    FitnessClass? GetById(int id);

    IReadOnlyList<FitnessClass> Filter(
        int? trainerId,
        DateTime? date);

    void Add(FitnessClass fitnessClass);

    void Update(
        int id,
        string name,
        Trainer trainer,
        int capacity,
        DateTime startTime,
        DateTime endTime);

    void Delete(int id);

    void BookClass(int classId, int memberId);

    void CancelClass(int classId);
}