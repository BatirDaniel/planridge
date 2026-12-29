using Planridge.Application.Common;
using Planridge.Application.Dtos;
using Planridge.Infrastructure.Persistence;
using Planridge.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.WorkPackages;

/// <summary>Entity-to-DTO mapping shared by every WorkPackages use case, kept in one place so the shape
/// returned to the frontend can't drift between operations.</summary>
internal static class WorkPackageMapper
{
    /// <summary>Replaces a work package's assignee set wholesale (used by both create and update).
    /// Ids that are not members of the project are ignored.</summary>
    public static async Task SetAssigneesAsync(AppDbContext db, WorkPackage wp, List<Guid>? assigneeIds)
    {
        var existing = await db.WorkPackageAssignees.Where(a => a.WorkPackageId == wp.Id).ToListAsync();
        db.WorkPackageAssignees.RemoveRange(existing);
        var requested = (assigneeIds ?? new List<Guid>()).Distinct().ToList();
        var memberIds = await db.ProjectMembers
            .Where(m => m.ProjectId == wp.ProjectId && requested.Contains(m.UserId))
            .Select(m => m.UserId).ToListAsync();
        foreach (var userId in memberIds)
            db.WorkPackageAssignees.Add(new WorkPackageAssignee { WorkPackageId = wp.Id, UserId = userId });
    }

    /// <exception cref="ValidationException">The parent is in another project, or the link would create a cycle.</exception>
    public static async Task EnsureValidParentAsync(AppDbContext db, Guid projectId, Guid? workPackageId, Guid? parentId)
    {
        var cursor = parentId;
        while (cursor != null)
        {
            if (cursor == workPackageId) throw new ValidationException("A task cannot be its own parent.");
            var parent = await db.WorkPackages.Where(w => w.Id == cursor && w.ProjectId == projectId)
                .Select(w => new { w.ParentId }).FirstOrDefaultAsync()
                ?? throw new ValidationException("The parent task was not found in this project.");
            cursor = parent.ParentId;
        }
    }

    public static List<Guid> ParseMentions(string? raw) =>
        string.IsNullOrWhiteSpace(raw) ? new List<Guid>() : raw.Split(',').Select(Guid.Parse).ToList();

    public static string? SerializeMentions(List<Guid>? ids) =>
        ids == null || ids.Count == 0 ? null : string.Join(',', ids);

    public static CommentDto ToCommentDto(Comment c) => new(
        c.Id, c.WorkPackageId, c.AuthorId, c.Author!.FullName, c.Author.AvatarColor,
        c.Text, c.ImageUrl, ParseMentions(c.MentionedUserIds), c.CreatedAt);

    public static WorkPackageDto ToDto(WorkPackage w) => new(
        w.Id, w.ProjectId, w.Sequence, w.Subject, w.Description, w.Type, w.Status, w.Priority,
        w.ParentId, w.Parent?.Subject,
        w.AuthorId, w.Author?.FullName ?? "",
        w.Assignees.Where(a => a.User != null).Select(a => new AssigneeDto(a.UserId, a.User!.FullName, a.User.AvatarColor)).ToList(),
        w.StartDate, w.DueDate, w.EstimatedHours, w.PercentDone,
        w.Position, w.CreatedAt, w.UpdatedAt,
        w.TimeEntries?.Sum(t => t.Hours) ?? 0);
}
