using FitnessCenterLibrary.Strategies;

namespace FitnessCenterLibrary.Factories;

public class VipPlanFactory : MembershipPlanFactory
{
    public override MembershipPlan CreatePlan()
    {
        return new MembershipPlan(
            "VIP",
            1500000,
            int.MaxValue,
            new RegularFeeStrategy()
        );
    }
}