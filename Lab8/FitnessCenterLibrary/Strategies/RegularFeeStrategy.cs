namespace FitnessCenterLibrary.Strategies;

public class RegularFeeStrategy : IFeeStrategy
{
    public decimal CalculateFee(decimal monthlyFee, int months)
    {
        decimal totalFee = monthlyFee * months;
        if (months >= 12) totalFee *= 0.85m;
        else if (months >= 6) totalFee *= 0.90m;
        else if (months >= 3) totalFee *= 0.95m;
        return totalFee;
    }
}
