namespace FitnessCenterLibrary.Services;

public interface IMemberService
{
    IReadOnlyList<Member> GetAll();

    Member? GetById(int id);

    IReadOnlyList<Member> Search(string? keyword);

    void Add(Member member);

    void Update(int id, string name);

    void Delete(int id);
}