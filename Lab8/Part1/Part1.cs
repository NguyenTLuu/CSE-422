using System;
using System.Collections.Generic;

class MemberManager
{
    private List<string> members = new List<string>();

    private const int BasicPlan = 1;
    private const int StandardPlan = 2;
    private const int VipPlan = 3;

    private const double BasicFee = 500000;
    private const double StandardFee = 800000;
    private const double VipFee = 1500000;

    private const double ShortTermDiscount = 0.05;
    private const double MediumTermDiscount = 0.10;
    private const double LongTermDiscount = 0.15;

    private const int ShortTermMonths = 3;
    private const int MediumTermMonths = 6;
    private const int LongTermMonths = 12;

    public double CalculateMembershipFee(int planType, int months)
    {
        if (months <= 0)
        {
            throw new ArgumentException("Invalid number of months.");
        }

        double totalFee = 0;

        if (planType == BasicPlan)
        {
            totalFee = BasicFee * months;
        }
        else if (planType == StandardPlan)
        {
            totalFee = StandardFee * months;
        }
        else if (planType == VipPlan)
        {
            totalFee = VipFee * months;
        }
        else
        {
            throw new ArgumentException("Invalid membership plan.");
        }

        if (months >= LongTermMonths)
        {
            totalFee -= totalFee * LongTermDiscount;
        }
        else if (months >= MediumTermMonths)
        {
            totalFee -= totalFee * MediumTermDiscount;
        }
        else if (months >= ShortTermMonths)
        {
            totalFee -= totalFee * ShortTermDiscount;
        }

        return totalFee;
    }
}

