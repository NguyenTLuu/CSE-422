using FitnessCenterLibrary.Strategies;

namespace FitnessCenterLibrary;

public class MembershipPlan
{
    public string Name { get; }
    public decimal MonthlyFee { get; }
    public int ClassLimit { get; }

    private IFeeStrategy _feeStrategy;

    public MembershipPlan(string name, decimal monthlyFee,
        int classLimit, IFeeStrategy feeStrategy)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Invalid plan name.");

        if (monthlyFee <= 0)
            throw new ArgumentException("Invalid monthly fee.");

        if (classLimit <= 0)
            throw new ArgumentException("Invalid class limit.");

        Name = name;
        MonthlyFee = monthlyFee;
        ClassLimit = classLimit;

        _feeStrategy = feeStrategy
            ?? throw new ArgumentNullException(nameof(feeStrategy));
    }

    public void SetFeeStrategy(IFeeStrategy feeStrategy)
    {
        _feeStrategy = feeStrategy
            ?? throw new ArgumentNullException(nameof(feeStrategy));
    }

    public decimal CalculateFee(int months)
    {
        if (months <= 0)
            throw new ArgumentException("Invalid duration.");

        return _feeStrategy.CalculateFee(MonthlyFee, months);
    }
}