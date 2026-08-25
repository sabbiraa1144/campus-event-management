using System;
using event_management_system.Models;
using event_management_system.Services;

var builder = WebApplication.CreateBuilder(args);


// =========================================
// MVC
// =========================================

builder.Services.AddControllersWithViews();


// =========================================
// APPLICATION DATA
// =========================================

var applicationData = new ApplicationData();


// =========================================
// SAMPLE USERS
// =========================================

applicationData.Users.Add(new User
{
    Id = 1,
    FullName = "Sabbir Ahamed",
    Email = "sabbir@example.com",
    StudentOrEmployeeId = "STU001",
    Role = UserRole.Student,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});

applicationData.Users.Add(new User
{
    Id = 2,
    FullName = "Almi Rahaman",
    Email = "almi@example.com",
    StudentOrEmployeeId = "STU002",
    Role = UserRole.Student,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});

applicationData.Users.Add(new User
{
    Id = 3,
    FullName = "Rahim Hasan",
    Email = "rahim@example.com",
    StudentOrEmployeeId = "STU003",
    Role = UserRole.Student,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});

applicationData.Users.Add(new User
{
    Id = 4,
    FullName = "Nusrat Jahan",
    Email = "nusrat@example.com",
    StudentOrEmployeeId = "STU004",
    Role = UserRole.Student,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});

applicationData.Users.Add(new User
{
    Id = 5,
    FullName = "Tanvir Ahmed",
    Email = "tanvir@example.com",
    StudentOrEmployeeId = "STU005",
    Role = UserRole.Student,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});


// =========================================
// FACULTY
// =========================================

applicationData.Users.Add(new User
{
    Id = 6,
    FullName = "Dr. Kamal Hossain",
    Email = "kamal@example.com",
    StudentOrEmployeeId = "FAC001",
    Role = UserRole.Faculty,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});


// =========================================
// COORDINATOR
// =========================================

applicationData.Users.Add(new User
{
    Id = 7,
    FullName = "Ayesha Rahman",
    Email = "ayesha@example.com",
    StudentOrEmployeeId = "COR001",
    Role = UserRole.Coordinator,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now
});


// =========================================
// EVENT NOTIFIER
// =========================================

var eventNotifier = new EventNotifier();

eventNotifier.NotificationTriggered += message =>
{
    Console.WriteLine(
        $"[NOTIFICATION] {DateTime.Now}: {message}"
    );
};


// =========================================
// REGISTER SERVICES
// =========================================

builder.Services.AddSingleton(applicationData);

builder.Services.AddSingleton(eventNotifier);

builder.Services.AddSingleton<EventService>();

builder.Services.AddSingleton<ResourceService>();

builder.Services.AddSingleton<RegistrationService>();

builder.Services.AddSingleton<ReservationService>();

builder.Services.AddSingleton<UserService>();

builder.Services.AddSingleton<NotificationService>();


// =========================================
// BUILD
// =========================================

var app = builder.Build();


// =========================================
// SAMPLE EVENTS
// =========================================

applicationData.Events.Add(new Event
{
    Id = 1,
    Title = "CSE Seminar",
    Description =
        "A seminar on modern software development and technology.",
    Category = EventCategory.Seminar,
    EventDate = DateTime.Today.AddDays(7),
    StartTime = DateTime.Today.AddDays(7).AddHours(10),
    EndTime = DateTime.Today.AddDays(7).AddHours(12),
    Capacity = 100,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
    IsCancelled = false
});

applicationData.Events.Add(new Event
{
    Id = 2,
    Title = "Programming Workshop",
    Description =
        "Hands-on programming workshop for university students.",
    Category = EventCategory.Workshop,
    EventDate = DateTime.Today.AddDays(14),
    StartTime = DateTime.Today.AddDays(14).AddHours(11),
    EndTime = DateTime.Today.AddDays(14).AddHours(14),
    Capacity = 50,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
    IsCancelled = false
});

applicationData.Events.Add(new Event
{
    Id = 3,
    Title = "Inter University Competition",
    Description =
        "A programming competition for university students.",
    Category = EventCategory.Competition,
    EventDate = DateTime.Today.AddDays(21),
    StartTime = DateTime.Today.AddDays(21).AddHours(9),
    EndTime = DateTime.Today.AddDays(21).AddHours(16),
    Capacity = 150,
    CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
    IsCancelled = false
});


// =========================================
// HTTP PIPELINE
// =========================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


// =========================================
// DEFAULT ROUTE
// =========================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


// =========================================
// RUN
// =========================================

app.Run();