namespace FitnessCenterLibrary;

public class Member : Person, INotifiable
{
    public MembershipPlan Plan { get; private set; }
    public DateTime ExpiryDate { get; private set; }

    private readonly List<Booking> _bookings = new();

    public IReadOnlyList<Booking> Bookings
        => _bookings.AsReadOnly();

    public Member(int id, string name,
        MembershipPlan plan, int months) : base(id, name)
    {
        if (months <= 0)
            throw new ArgumentException("Invalid duration.");

        Plan = plan ?? throw new ArgumentNullException(nameof(plan));
        ExpiryDate = DateTime.Now.AddMonths(months);
    }

    public bool IsActive()
    {
        return DateTime.Now < ExpiryDate;
    }

    internal void AddBooking(Booking booking)
    {
        _bookings.Add(booking);
    }

    public override string GetRole()
    {
        return "Member";
    }

    public void Notify(string message)
    {
        Console.WriteLine($"Notification to {Name}: {message}");
    }
}