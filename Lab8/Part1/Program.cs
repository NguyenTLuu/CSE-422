using System;

MemberManager manager = new MemberManager();

Console.WriteLine("===== TEST MEMBERSHIP FEE =====");

Console.WriteLine("Basic - 1 month: "
    + manager.CalculateMembershipFee(1, 1));

Console.WriteLine("Basic - 3 months: "
    + manager.CalculateMembershipFee(1, 3));

Console.WriteLine("Standard - 5 months: "
    + manager.CalculateMembershipFee(2, 5));

Console.WriteLine("Standard - 6 months: "
    + manager.CalculateMembershipFee(2, 6));

Console.WriteLine("VIP - 11 months: "
    + manager.CalculateMembershipFee(3, 11));

Console.WriteLine("VIP - 12 months: "
    + manager.CalculateMembershipFee(3, 12));