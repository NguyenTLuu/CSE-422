namespace FitnessCenterLibrary.Strategies;

public interface IFeeStrategy { decimal CalculateFee(decimal monthlyFee, int months); }
