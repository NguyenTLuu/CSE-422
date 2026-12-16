using FitnessCenterLibrary.Observers;
using FitnessCenterLibrary.Repositories;

namespace FitnessCenterLibrary;

public class FitnessClass : IEntity
{
    public int Id { get; }

    public string Name { get; private set; }
    public Trainer Trainer { get; private set; }
    public int Capacity { get; private set; }

    public DateTime StartTime { get; private set; }
    public DateTime EndTime { get; private set; }

    public bool IsCancelled { get; private set; }

    private readonly List<Booking> _bookings = new();
    private readonly List<IClassObserver> _observers = new();

    public IReadOnlyList<Booking> Bookings
        => _bookings.AsReadOnly();

    public event EventHandler? ClassCancelled;
    public event EventHandler? ClassChanged;

    public FitnessClass(
        string name,
        Trainer trainer,
        int capacity,
        DateTime startTime,
        DateTime endTime,
        int id = 1)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid ID.");

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid class name.");

        if (capacity <= 0)
            throw new ArgumentException("Invalid capacity.");

        if (endTime <= startTime)
            throw new ArgumentException("Invalid class time.");

        Id = id;
        Name = name;

        Trainer = trainer
            ?? throw new ArgumentNullException(nameof(trainer));

        Capacity = capacity;
        StartTime = startTime;
        EndTime = endTime;

        ClassCancelled += (sender, args) =>
        {
            NotifyObservers($"{Name} has been cancelled.");
        };

        ClassChanged += (sender, args) =>
        {
            NotifyObservers($"{Name} has been changed.");
        };
    }

    public void Subscribe(IClassObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IClassObserver observer)
    {
        _observers.Remove(observer);
    }

    private void NotifyObservers(string message)
    {
        foreach (IClassObserver observer in _observers)
        {
            observer.Update(message);
        }
    }

    public void Book(
        Member member,
        IClassObserver? observer = null)
    {
        if (IsCancelled)
            throw new InvalidOperationException(
                "Class is cancelled.");

        if (!member.IsActive() ||
            StartTime >= member.ExpiryDate)
        {
            throw new InvalidOperationException(
                "Membership is inactive.");
        }

        if (_bookings.Count >= Capacity)
            throw new InvalidOperationException(
                "Class is full.");

        int bookedClasses = member.Bookings.Count(b =>
            !b.FitnessClass.IsCancelled &&
            b.FitnessClass.StartTime.Month == StartTime.Month &&
            b.FitnessClass.StartTime.Year == StartTime.Year);

        if (bookedClasses >= member.Plan.ClassLimit)
            throw new InvalidOperationException(
                "Plan limit reached.");

        bool hasOverlap = member.Bookings.Any(b =>
            !b.FitnessClass.IsCancelled &&
            StartTime < b.FitnessClass.EndTime &&
            EndTime > b.FitnessClass.StartTime);

        if (hasOverlap)
            throw new InvalidOperationException(
                "Booking time overlaps.");

        Booking booking = new Booking(member, this);

        _bookings.Add(booking);
        member.AddBooking(booking);

        Subscribe(observer ?? new PushObserver(member.Name));
    }

    public void Cancel()
    {
        if (IsCancelled)
            return;

        IsCancelled = true;

        ClassCancelled?.Invoke(this, EventArgs.Empty);
    }

    private void ValidateSchedule(
        DateTime startTime,
        DateTime endTime)
    {
        if (IsCancelled)
            throw new InvalidOperationException(
                "Class is cancelled.");

        if (endTime <= startTime)
            throw new ArgumentException(
                "Invalid class time.");

        foreach (Booking booking in _bookings)
        {
            Member member = booking.Member;

            if (!member.IsActive() ||
                startTime >= member.ExpiryDate)
            {
                throw new InvalidOperationException(
                    "Membership is inactive.");
            }

            bool hasOverlap = member.Bookings.Any(b =>
                b.FitnessClass != this &&
                !b.FitnessClass.IsCancelled &&
                startTime < b.FitnessClass.EndTime &&
                endTime > b.FitnessClass.StartTime);

            if (hasOverlap)
                throw new InvalidOperationException(
                    "New schedule overlaps another booking.");

            int bookedClasses = member.Bookings.Count(b =>
                b.FitnessClass != this &&
                !b.FitnessClass.IsCancelled &&
                b.FitnessClass.StartTime.Month == startTime.Month &&
                b.FitnessClass.StartTime.Year == startTime.Year);

            if (bookedClasses >= member.Plan.ClassLimit)
                throw new InvalidOperationException(
                    "Plan limit reached.");
        }
    }

    public void ChangeSchedule(
        DateTime startTime,
        DateTime endTime)
    {
        ValidateSchedule(startTime, endTime);

        StartTime = startTime;
        EndTime = endTime;

        ClassChanged?.Invoke(this, EventArgs.Empty);
    }

    public void UpdateDetails(
        string name,
        Trainer trainer,
        int capacity,
        DateTime startTime,
        DateTime endTime)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Invalid class name.");

        if (trainer == null)
            throw new ArgumentNullException(nameof(trainer));

        if (capacity <= 0)
            throw new ArgumentException(
                "Invalid capacity.");

        if (capacity < _bookings.Count)
            throw new InvalidOperationException(
                "Capacity cannot be less than total bookings.");

        ValidateSchedule(startTime, endTime);

        Name = name.Trim();
        Trainer = trainer;
        Capacity = capacity;
        StartTime = startTime;
        EndTime = endTime;

        ClassChanged?.Invoke(this, EventArgs.Empty);
    }
}