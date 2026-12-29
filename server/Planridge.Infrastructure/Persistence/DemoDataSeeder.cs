using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence.Entities;

namespace Planridge.Infrastructure.Persistence;

/// <summary>
/// Fills an empty database with a small fictional team and three projects. Runs only when a password for the
/// demo accounts is passed in <c>Demo:Password</c>, so no credentials are stored in the repository.
/// </summary>
public class DemoDataSeeder
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public DemoDataSeeder(AppDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task SeedAsync(string? password)
    {
        if (string.IsNullOrWhiteSpace(password) || await _db.Users.AnyAsync()) return;

        var ana = await AddUser("Ana Marin", "ana", "Product manager", "Product", "#4f46e5", SystemRole.Admin, password);
        var luca = await AddUser("Luca Rossi", "luca", "Frontend engineer", "Engineering", "#0891b2", SystemRole.Member, password);
        var mia = await AddUser("Mia Chen", "mia", "Designer", "Design", "#be185d", SystemRole.Member, password);
        var omar = await AddUser("Omar Haddad", "omar", "Backend engineer", "Engineering", "#b45309", SystemRole.Manager, password);

        var app = AddProject("Harbor Mobile App", "harbor-app", "Booking and check-in for ferry passengers.", "#4f46e5", ana, luca, mia, omar);
        var site = AddProject("Website Relaunch", "website", "New marketing site with a faster booking flow.", "#0d9488", ana, luca, mia);
        var office = AddProject("Office Move", "office", "Everything needed to open the new office on time.", "#b45309", ana, omar);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var n = 0;
        WorkPackage Task(Project project, string subject, WorkPackageType type, WorkPackageStatus status,
            WorkPackagePriority priority, int start, int due, int percent, double estimate, params ApplicationUser[] assignees)
        {
            n++;
            var wp = new WorkPackage
            {
                Project = project, Sequence = project.WorkPackages.Count + 1, Subject = subject, Type = type, Status = status,
                Priority = priority, StartDate = today.AddDays(start), DueDate = today.AddDays(due), PercentDone = percent,
                EstimatedHours = estimate, Author = ana, Position = n * 1024, CreatedAt = DateTime.UtcNow.AddDays(-20).AddHours(n),
            };
            foreach (var user in assignees) wp.Assignees.Add(new WorkPackageAssignee { User = user });
            project.WorkPackages.Add(wp);
            return wp;
        }

        const WorkPackageType T = WorkPackageType.Task, F = WorkPackageType.Feature, B = WorkPackageType.Bug;
        const WorkPackageStatus New = WorkPackageStatus.New, Doing = WorkPackageStatus.InProgress, Review = WorkPackageStatus.InReview,
            Hold = WorkPackageStatus.OnHold, Done = WorkPackageStatus.Closed;
        const WorkPackagePriority Low = WorkPackagePriority.Low, Normal = WorkPackagePriority.Normal, High = WorkPackagePriority.High,
            Urgent = WorkPackagePriority.Immediate;

        var checkIn = Task(app, "Mobile check-in with a boarding code", F, Doing, High, -6, 3, 60, 24, luca, ana);
        checkIn.Description = "Passengers open their booking, confirm who is travelling and get a code that works offline.";
        var offline = Task(app, "Keep the boarding code available offline", T, Doing, High, -2, 2, 35, 10, luca);
        offline.Parent = checkIn;
        var screens = Task(app, "Design empty and error states for check-in", T, Review, Normal, -5, 1, 90, 8, mia, ana);
        screens.Parent = checkIn;
        var timetable = Task(app, "Timetable shows yesterday's sailings after midnight", B, New, Urgent, -1, -1, 0, 4, omar, ana);
        Task(app, "Send a push message when a sailing is delayed", F, New, Normal, 2, 11, 0, 16, omar);
        Task(app, "Let passengers change a booking", F, New, Normal, 6, 18, 0, 30, luca, omar);
        Task(app, "Agree refund rules with the ferry operators", T, Hold, High, -8, 6, 20, 6, ana);
        Task(app, "Sign in with an email link", F, Done, Normal, -19, -9, 100, 14, omar);
        Task(app, "Set up crash reporting", T, Done, Low, -16, -11, 100, 5, luca);
        Task(site, "Write the new home page copy", T, Review, Normal, -7, 1, 80, 9, ana);
        Task(site, "Build the route finder", F, Doing, High, -4, 5, 45, 22, luca);
        Task(site, "Photograph the terminals", T, New, Low, 3, 9, 0, 12, mia);
        Task(site, "Choose the type and color system", T, Done, Normal, -18, -10, 100, 11, mia);
        Task(site, "Redirect old booking links", T, New, High, 4, 8, 0, 6, luca, ana);
        Task(office, "Sign the lease", T, Done, Urgent, -20, -12, 100, 3, ana);
        Task(office, "Order desks and chairs", T, Doing, Normal, -3, 4, 50, 5, omar);
        Task(office, "Book the internet installation", T, New, High, 0, 2, 0, 2, omar, ana);

        void Log(WorkPackage wp, ApplicationUser user, int day, double hours, string comment) =>
            _db.TimeEntries.Add(new TimeEntry { WorkPackage = wp, User = user, SpentOn = today.AddDays(day), Hours = hours, Comment = comment });
        Log(checkIn, luca, -5, 6, "Booking lookup"); Log(checkIn, luca, -4, 5.5, "Boarding code screen");
        Log(checkIn, ana, -3, 2, "Acceptance criteria"); Log(offline, luca, -2, 4, "Local storage");
        Log(offline, luca, -1, 3.5, "Expiry rules"); Log(screens, mia, -4, 5, "First draft");
        Log(screens, mia, -2, 3, "Changes after review"); Log(timetable, omar, -1, 1.5, "Reproduced the bug");
        Log(screens, ana, -1, 1.5, "Design review");

        void Say(WorkPackage wp, ApplicationUser user, double hoursAgo, string text) =>
            _db.Comments.Add(new Comment { WorkPackage = wp, Author = user, Text = text, CreatedAt = DateTime.UtcNow.AddHours(-hoursAgo) });
        Say(checkIn, mia, 30, "The code needs to stay readable at full brightness on small phones. I added a version for that.");
        Say(checkIn, luca, 26, "Thanks, I will use the larger layout.");
        Say(timetable, omar, 5, "The date is compared in UTC. Fix is on the way.");

        void Meet(Project project, string title, int day, int hour, int minutes, params ApplicationUser[] people)
        {
            var start = DateTime.UtcNow.Date.AddDays(day).AddHours(hour);
            var ev = new CalendarEvent { Project = project, Title = title, StartsAt = start, EndsAt = start.AddMinutes(minutes), CreatedBy = ana };
            foreach (var person in people) ev.Attendees.Add(new CalendarEventAttendee { User = person, Response = AttendeeResponse.Accepted });
            _db.CalendarEvents.Add(ev);
        }
        Meet(app, "Sprint review", 1, 9, 60, ana, luca, mia, omar);
        Meet(app, "Refund rules with operators", 2, 12, 45, ana, omar);
        Meet(site, "Copy review", 3, 8, 30, ana, mia);

        WikiPage Page(Project project, string title, string slug, string html, WikiPage? parent = null, WikiNodeType type = WikiNodeType.Page)
        {
            var page = new WikiPage { Project = project, Title = title, Slug = slug, Content = html, Parent = parent, NodeType = type, CreatedBy = ana, UpdatedBy = ana };
            _db.WikiPages.Add(page);
            return page;
        }
        Page(app, "Check-in rules", "check-in-rules",
            "<h2>When check-in opens</h2><p>Check-in opens 24 hours before departure and closes 20 minutes before it.</p>" +
            "<h2>What passengers need</h2><ul><li><p>A booking reference</p></li><li><p>The name on the booking</p></li></ul>" +
            "<blockquote><p>The boarding code must work without a connection. Coverage at the terminals is poor.</p></blockquote>");
        var releases = Page(app, "Releases", "releases", "", null, WikiNodeType.Folder);
        Page(app, "Release checklist", "release-checklist", "<p>Run through this list before each store submission.</p>", releases);

        foreach (var (type, title, body, wp) in new[]
        {
            ("newComment", "Omar Haddad commented", timetable.Subject, timetable),
            ("taskAssigned", "Mia Chen assigned you a task", screens.Subject, screens),
        })
            _db.Notifications.Add(new Notification { Recipient = ana, Actor = omar, Type = type, Title = title, Body = body, Project = app, WorkPackage = wp });

        await _db.SaveChangesAsync();
    }

    private async Task<ApplicationUser> AddUser(string name, string mailbox, string job, string department, string color, SystemRole role, string password)
    {
        var email = $"{mailbox}@planridge.example";
        var parts = name.Split(' ', 2);
        var user = new ApplicationUser
        {
            UserName = email, Email = email, FullName = name, FirstName = parts[0], LastName = parts[1], JobTitle = job,
            Department = department, AvatarColor = color, Role = role, IsAdmin = role == SystemRole.Admin,
        };
        var result = await _users.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Demo:Password was rejected: " + string.Join(" ", result.Errors.Select(e => e.Description)));
        return user;
    }

    private Project AddProject(string name, string identifier, string description, string color, ApplicationUser owner, params ApplicationUser[] members)
    {
        var project = new Project { Name = name, Identifier = identifier, Description = description, Color = color, CreatedById = owner.Id };
        project.Members.Add(new ProjectMember { User = owner, Role = ProjectRole.Owner });
        foreach (var member in members) project.Members.Add(new ProjectMember { User = member, Role = ProjectRole.Member });
        _db.Projects.Add(project);
        return project;
    }
}
