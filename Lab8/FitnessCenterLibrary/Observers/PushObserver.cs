namespace FitnessCenterLibrary.Observers;

public class PushObserver : IClassObserver
{
    private readonly string _recipient;
    public PushObserver(string recipient) { _recipient = recipient; }
    public void Update(string message)
    {
        Console.WriteLine($"[Push] To {_recipient}: {message}");
    }
}
