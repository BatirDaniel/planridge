using Planridge.Application.Common;
using Planridge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.Projects;

/// <summary>Deletes a project. The caller's Owner role must already be checked by the controller.</summary>
public class DeleteProject
{
    private readonly AppDbContext _db;

    public DeleteProject(AppDbContext db) => _db = db;

    /// <exception cref="NotFoundException">The project no longer exists.</exception>
    public async Task Handle(Guid projectId)
    {
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId)
            ?? throw new NotFoundException();

        // These rows reference the project, or each other, through Restrict FKs. Clear them before the
        // project's own cascade runs, all in one transaction so a failure leaves nothing half-deleted.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        await _db.Notifications.Where(n => n.ProjectId == projectId).ExecuteDeleteAsync();
        await _db.CalendarEvents.Where(e => e.ProjectId == projectId).ExecuteDeleteAsync();
        await _db.WorkPackages.Where(w => w.ProjectId == projectId && w.ParentId != null)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.ParentId, (Guid?)null));
        await _db.WikiPages.Where(w => w.ProjectId == projectId && w.ParentId != null)
            .ExecuteUpdateAsync(s => s.SetProperty(w => w.ParentId, (Guid?)null));

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
