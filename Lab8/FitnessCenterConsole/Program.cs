using FitnessCenterLibrary;
using FitnessCenterLibrary.Factories;
using FitnessCenterLibrary.Strategies;
using FitnessCenterLibrary.Observers;
using FitnessCenterLibrary.Services;
using FitnessCenterLibrary.Repositories;
using Microsoft.Extensions.DependencyInjection;

TestPart2();
TestPart3();
TestPart4();
static void TestPart2()
{
    Console.WriteLine("===== PART 2 =====");

    // Create membership plan
    MembershipPlanFactory factory = new BasicPlanFactory();
    MembershipPlan plan = factory.CreatePlan();

    // Create members
    Member member1 = new Member(1, "Nam", plan, 3);
    Member member2 = new Member(2, "An", plan, 6);
    Member member3 = new Member(3, "Minh", plan, 3);

    // Create trainer
    Trainer trainer = new Trainer(1, "John", "Yoga");

    // Test polymorphism
    Person[] people = { member1, trainer };

    foreach (Person person in people)
    {
        Console.WriteLine($"{person.Name}: {person.GetRole()}");
    }

    // Test membership fee
    Console.WriteLine($"Membership fee: {plan.CalculateFee(3)}");

    // Create fitness class
    FitnessClass yogaClass = new FitnessClass(
        "Yoga",
        trainer,
        2,
        DateTime.Today.AddDays(1).AddHours(8),
        DateTime.Today.AddDays(1).AddHours(9)
    );

    // Test booking
    yogaClass.Book(member1);
    yogaClass.Book(member2);

    Console.WriteLine("Booking successful.");
    Console.WriteLine($"Total bookings: {yogaClass.Bookings.Count}");

    // Test full class
    try
    {
        yogaClass.Book(member3);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }

    // Test payment record
    Payment payment = new Payment(
        1,
        member1.Id,
        plan.CalculateFee(3),
        DateTime.Now
    );

    Console.WriteLine($"Payment amount: {payment.Amount}");

    // Test cancellation event
    Console.WriteLine("\nCancelling class...");
    yogaClass.Cancel();
}

static void TestPart3()
{
    Console.WriteLine("\n===== PART 3 =====");

    // Factory Method Pattern
    Console.WriteLine("\n--- Factory Method ---");

    MembershipPlanFactory basicFactory = new BasicPlanFactory();
    MembershipPlanFactory standardFactory = new StandardPlanFactory();
    MembershipPlanFactory vipFactory = new VipPlanFactory();

    MembershipPlan basic = basicFactory.CreatePlan();
    MembershipPlan standard = standardFactory.CreatePlan();
    MembershipPlan vip = vipFactory.CreatePlan();

    Console.WriteLine($"{basic.Name}: {basic.MonthlyFee} VND");
    Console.WriteLine($"{standard.Name}: {standard.MonthlyFee} VND");
    Console.WriteLine($"{vip.Name}: {vip.MonthlyFee} VND");

    // Strategy Pattern
    Console.WriteLine("\n--- Strategy ---");

    Console.WriteLine(
        $"Regular fee: {basic.CalculateFee(6)} VND");

    basic.SetFeeStrategy(new PromotionFeeStrategy());

    Console.WriteLine(
        $"Promotion fee: {basic.CalculateFee(6)} VND");

    basic.SetFeeStrategy(new RegularFeeStrategy());

    // Observer Pattern
    Console.WriteLine("\n--- Observer ---");

    Member member1 = new Member(1, "Nam", basic, 6);
    Member member2 = new Member(2, "An", standard, 6);
    Member member3 = new Member(3, "Minh", vip, 6);

    Trainer trainer = new Trainer(1, "John", "Yoga");

    FitnessClass yogaClass = new FitnessClass(
        "Yoga",
        trainer,
        5,
        DateTime.Today.AddDays(1).AddHours(8),
        DateTime.Today.AddDays(1).AddHours(9)
    );

    yogaClass.Book(member1, new EmailObserver(member1.Name));
    yogaClass.Book(member2, new SmsObserver(member2.Name));
    yogaClass.Book(member3, new PushObserver(member3.Name));

    Console.WriteLine("Changing class schedule...");

    yogaClass.ChangeSchedule(
        DateTime.Today.AddDays(1).AddHours(10),
        DateTime.Today.AddDays(1).AddHours(11)
    );

    Console.WriteLine("\nCancelling class...");

    yogaClass.Cancel();

    // Singleton Pattern
    Console.WriteLine("\n--- Singleton ---");

    ServiceCollection services = new ServiceCollection();

    services.AddSingleton<ILogger, AppLogger>();

    using ServiceProvider provider =
        services.BuildServiceProvider();

    ILogger logger1 = provider.GetRequiredService<ILogger>();
    ILogger logger2 = provider.GetRequiredService<ILogger>();

    logger1.Log("Application started.");
    logger2.Log("Class cancelled successfully.");

    Console.WriteLine(
        $"Same instance: {ReferenceEquals(logger1, logger2)}");
}

static void TestPart4()
{
    Console.WriteLine("\n===== PART 4 =====");

    // 1. Generic Repository
    Console.WriteLine("\n--- Generic Repository ---");

    MembershipPlan plan =
        new BasicPlanFactory().CreatePlan();

    IRepository<Member> memberRepository =
        new GenericRepository<Member>();

    Member member1 = new Member(1, "Nam", plan, 3);
    Member member2 = new Member(2, "An", plan, 6);

    memberRepository.Add(member1);
    memberRepository.Add(member2);

    Console.WriteLine(
        $"Total members: {memberRepository.GetAll().Count}");

    Member? foundMember = memberRepository.GetById(1);

    Console.WriteLine($"Found member: {foundMember?.Name}");

    memberRepository.Remove(2);

    Console.WriteLine(
        $"Members after removal: {memberRepository.GetAll().Count}");


    // Repository for FitnessClass
    IRepository<FitnessClass> classRepository =
        new GenericRepository<FitnessClass>();

    Trainer trainer = new Trainer(1, "John", "Yoga");

    FitnessClass yogaClass = new FitnessClass(
        "Yoga",
        trainer,
        10,
        DateTime.Today.AddDays(1).AddHours(8),
        DateTime.Today.AddDays(1).AddHours(9),
        id: 1
    );

    FitnessClass boxingClass = new FitnessClass(
        "Boxing",
        trainer,
        15,
        DateTime.Today.AddDays(1).AddHours(10),
        DateTime.Today.AddDays(1).AddHours(11),
        id: 2
    );

    classRepository.Add(yogaClass);
    classRepository.Add(boxingClass);

    Console.WriteLine(
        $"Total classes: {classRepository.GetAll().Count}");

    FitnessClass? foundClass = classRepository.GetById(2);

    Console.WriteLine($"Found class: {foundClass?.Name}");


    // 2. Decorator Pattern
    Console.WriteLine("\n--- Decorator Pattern ---");

    IFitnessClassService originalService =
        new FitnessClassService(classRepository);

    CachedFitnessClassService cachedService =
        new CachedFitnessClassService(originalService);

    Console.WriteLine("\nFirst query:");

    foreach (FitnessClass fitnessClass
        in cachedService.GetAllClasses())
    {
        Console.WriteLine(fitnessClass.Name);
    }

    Console.WriteLine("\nSecond query:");

    foreach (FitnessClass fitnessClass
        in cachedService.GetAllClasses())
    {
        Console.WriteLine(fitnessClass.Name);
    }

    Console.WriteLine("\nThird query after clearing cache:");

    cachedService.ClearCache();

    foreach (FitnessClass fitnessClass
        in cachedService.GetAllClasses())
    {
        Console.WriteLine(fitnessClass.Name);
    }
}