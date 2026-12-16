using FitnessCenterLibrary.Strategies;

namespace FitnessCenterLibrary.Factories;

public class BasicPlanFactory : MembershipPlanFactory
{
    public override MembershipPlan CreatePlan()
    {
        return new MembershipPlan(
            "Basic",
            500000,
            8,
            new RegularFeeStrategy()
        );
    }
}