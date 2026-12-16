namespace FitnessCenterLibrary.Strategies;

public class PromotionFeeStrategy : IFeeStrategy
{
    public decimal CalculateFee(decimal monthlyFee, int months)
    {
        return new RegularFeeStrategy().CalculateFee(monthlyFee, months) * 0.90m;
    }
}
