namespace FitnessCenterLibrary.Observers;

public class EmailObserver : IClassObserver
{
    private readonly string _recipient;
    public EmailObserver(string recipient) { _recipient = recipient; }
    public void Update(string message)
    {
        Console.WriteLine($"[Email] To {_recipient}: {message}");
    }
}
