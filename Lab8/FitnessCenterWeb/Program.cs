using FitnessCenterLibrary;
using FitnessCenterLibrary.Factories;
using FitnessCenterLibrary.Repositories;
using FitnessCenterLibrary.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Generic Repository
builder.Services.AddSingleton<
    IRepository<Member>,
    GenericRepository<Member>>();

builder.Services.AddSingleton<
    IRepository<Trainer>,
    GenericRepository<Trainer>>();

builder.Services.AddSingleton<
    IRepository<FitnessClass>,
    GenericRepository<FitnessClass>>();

// Member Service
builder.Services.AddSingleton<
    IMemberService,
    MemberService>();

// Original Fitness Class Service
builder.Services.AddSingleton<FitnessClassService>();

// Decorator Pattern
builder.Services.AddSingleton<IFitnessClassService>(
    provider =>
    {
        var service =
            provider.GetRequiredService<FitnessClassService>();

        return new CachedFitnessClassService(service);
    });

// Singleton Logger
builder.Services.AddSingleton<
    FitnessCenterLibrary.Services.ILogger,
    AppLogger>();

var app = builder.Build();

// Seed sample data
SeedData(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

static void SeedData(IServiceProvider services)
{
    var memberRepository =
        services.GetRequiredService<IRepository<Member>>();

    var trainerRepository =
        services.GetRequiredService<IRepository<Trainer>>();

    var classRepository =
        services.GetRequiredService<IRepository<FitnessClass>>();

    // Membership plans
    MembershipPlan basic =
        new BasicPlanFactory().CreatePlan();

    MembershipPlan standard =
        new StandardPlanFactory().CreatePlan();

    MembershipPlan vip =
        new VipPlanFactory().CreatePlan();

    // Members
    memberRepository.Add(
        new Member(1, "Nguyen Van Nam", basic, 3));

    memberRepository.Add(
        new Member(2, "Tran Van An", standard, 6));

    memberRepository.Add(
        new Member(3, "Le Van Minh", vip, 12));

    // Trainers
    Trainer trainer1 =
        new Trainer(1, "John", "Yoga");

    Trainer trainer2 =
        new Trainer(2, "David", "Boxing");

    Trainer trainer3 =
        new Trainer(3, "Anna", "Pilates");

    trainerRepository.Add(trainer1);
    trainerRepository.Add(trainer2);
    trainerRepository.Add(trainer3);

    // Fitness classes
    DateTime tomorrow = DateTime.Today.AddDays(1);

    classRepository.Add(new FitnessClass(
        "Yoga",
        trainer1,
        10,
        tomorrow.AddHours(8),
        tomorrow.AddHours(9),
        id: 1));

    classRepository.Add(new FitnessClass(
        "Boxing",
        trainer2,
        15,
        tomorrow.AddHours(10),
        tomorrow.AddHours(11),
        id: 2));

    classRepository.Add(new FitnessClass(
        "Pilates",
        trainer3,
        10,
        tomorrow.AddHours(14),
        tomorrow.AddHours(15),
        id: 3));
}