namespace FitnessCenterLibrary;

public class Booking
{
    public Member Member { get; }
    public FitnessClass FitnessClass { get; }

    internal Booking(Member member, FitnessClass fitnessClass)
    {
        Member = member;
        FitnessClass = fitnessClass;
    }
}