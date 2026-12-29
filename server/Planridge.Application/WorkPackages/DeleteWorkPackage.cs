using Planridge.Application.Common;
using Planridge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.WorkPackages;

/// <summary>Deletes a work package. Unlinks everything that points at it through a Restrict FK
/// first: calendar events, notifications and subtasks (which become top-level tasks).</summary>
public class DeleteWorkPackage
{
    private readonly AppDbContext _db;

    public DeleteWorkPackage(AppDbContext db) => _db = db;

    /// <exception cref="NotFoundException">No such work package in this project.</exception>
    public async Task Handle(Guid projectId, Guid id)
    {
        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == id && w.ProjectId == projectId)
            ?? throw new NotFoundException();

        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _db.CalendarEvents.Where(e => e.WorkPackageId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.WorkPackageId, (Guid?)null));

        await _db.Notifications.Where(n => n.WorkPackageId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.WorkPackageId, (Guid?)null));
        await _db.WorkPackages.Where(w => w.ParentId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.ParentId, (Guid?)null));

        _db.WorkPackages.Remove(wp);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
