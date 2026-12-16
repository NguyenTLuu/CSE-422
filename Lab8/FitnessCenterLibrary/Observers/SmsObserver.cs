namespace FitnessCenterLibrary.Observers;

public class SmsObserver : IClassObserver
{
    private readonly string _recipient;
    public SmsObserver(string recipient) { _recipient = recipient; }
    public void Update(string message)
    {
        Console.WriteLine($"[SMS] To {_recipient}: {message}");
    }
}
