using Microsoft.EntityFrameworkCore;
using Planridge.Application.Dtos;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence;

namespace Planridge.Application.Overview;

public record StatusCountDto(WorkPackageStatus Status, int Count);

public record OverviewDto(
    int OpenTasks, int OverdueTasks, int DueThisWeek, double HoursLoggedThisWeek,
    List<StatusCountDto> StatusCounts, List<CalendarTaskDto> NextTasks);

/// <summary>What the signed-in user needs to act on, across every project they are a member of.</summary>
public class OverviewQueries
{
    private const int NextTaskCount = 8;
    private readonly AppDbContext _db;

    public OverviewQueries(AppDbContext db) => _db = db;

    /// <param name="today">The caller's local date, so "overdue" matches their calendar rather than UTC.</param>
    public async Task<OverviewDto> Get(Guid userId, DateOnly today)
    {
        var inAWeek = today.AddDays(7);
        var mine = _db.WorkPackages.Where(w =>
            w.Assignees.Any(a => a.UserId == userId) && w.Project!.Members.Any(m => m.UserId == userId));
        var open = mine.Where(w => w.Status != WorkPackageStatus.Closed && w.Status != WorkPackageStatus.Rejected);

        var statusCounts = await mine.GroupBy(w => w.Status)
            .Select(g => new StatusCountDto(g.Key, g.Count())).ToListAsync();
        var overdue = await open.CountAsync(w => w.DueDate < today);
        var dueThisWeek = await open.CountAsync(w => w.DueDate >= today && w.DueDate < inAWeek);
        var hours = await _db.TimeEntries
            .Where(t => t.UserId == userId && t.SpentOn > today.AddDays(-7) && t.SpentOn <= today)
            .SumAsync(t => t.Hours);

        var next = await open
            .OrderBy(w => w.DueDate == null).ThenBy(w => w.DueDate).ThenByDescending(w => w.Priority).ThenBy(w => w.CreatedAt)
            .Take(NextTaskCount)
            .Include(w => w.Project).Include(w => w.Assignees).ThenInclude(a => a.User)
            .ToListAsync();

        return new OverviewDto(
            statusCounts.Where(s => s.Status is not (WorkPackageStatus.Closed or WorkPackageStatus.Rejected)).Sum(s => s.Count),
            overdue, dueThisWeek, hours,
            statusCounts.OrderBy(s => s.Status).ToList(),
            next.Select(w => new CalendarTaskDto(
                w.Id, w.ProjectId, w.Project!.Name, w.Project.Color, w.Project.Identifier,
                w.Sequence, w.Subject, w.Type, w.Status, w.Priority,
                w.StartDate, w.DueDate, w.EstimatedHours, w.PercentDone,
                w.Assignees.Select(a => new AssigneeDto(a.UserId, a.User!.FullName, a.User.AvatarColor)).ToList())).ToList());
    }
}
