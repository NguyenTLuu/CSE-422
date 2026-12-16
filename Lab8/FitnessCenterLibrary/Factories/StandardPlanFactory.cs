using FitnessCenterLibrary.Strategies;

namespace FitnessCenterLibrary.Factories;

public class StandardPlanFactory : MembershipPlanFactory
{
    public override MembershipPlan CreatePlan()
    {
        return new MembershipPlan(
            "Standard",
            800000,
            16,
            new RegularFeeStrategy()
        );
    }
}