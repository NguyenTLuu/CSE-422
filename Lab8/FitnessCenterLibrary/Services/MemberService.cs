using FitnessCenterLibrary.Repositories;

namespace FitnessCenterLibrary.Services;

public class MemberService : IMemberService
{
    private readonly IRepository<Member> _repository;

    public MemberService(IRepository<Member> repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<Member> GetAll()
    {
        return _repository.GetAll();
    }

    public Member? GetById(int id)
    {
        return _repository.GetById(id);
    }

    public IReadOnlyList<Member> Search(string? keyword)
    {
        var members = _repository.GetAll();

        if (string.IsNullOrWhiteSpace(keyword))
            return members;

        keyword = keyword.Trim();

        return members.Where(member =>
            member.Name.Contains(
                keyword,
                StringComparison.OrdinalIgnoreCase)
            ||
            member.Id.ToString() == keyword
        ).ToList();
    }

    public void Add(Member member)
    {
        _repository.Add(member);
    }

    public void Update(int id, string name)
    {
        Member member = _repository.GetById(id)
            ?? throw new InvalidOperationException(
                "Member not found.");

        member.UpdateName(name);
    }

    public void Delete(int id)
    {
        Member member = _repository.GetById(id)
            ?? throw new InvalidOperationException(
                "Member not found.");

        bool hasActiveBooking = member.Bookings.Any(b =>
            !b.FitnessClass.IsCancelled &&
            b.FitnessClass.EndTime > DateTime.Now);

        if (hasActiveBooking)
            throw new InvalidOperationException(
                "Cannot delete a member with active bookings.");

        _repository.Remove(id);
    }
}