using Planridge.Application.Common;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.Projects;

/// <summary>Removes a member from a project. The caller's Admin+ role must already be checked by the controller.</summary>
public class RemoveProjectMember
{
    private readonly AppDbContext _db;

    public RemoveProjectMember(AppDbContext db) => _db = db;

    /// <exception cref="NotFoundException">The member row doesn't exist on this project.</exception>
    /// <exception cref="ValidationException">Only an Owner can remove an Owner, and one Owner must remain.</exception>
    public async Task Handle(Guid projectId, Guid memberId, ProjectRole actorRole)
    {
        var member = await _db.ProjectMembers.FirstOrDefaultAsync(m => m.Id == memberId && m.ProjectId == projectId)
            ?? throw new NotFoundException();

        if (member.Role == ProjectRole.Owner)
        {
            if (actorRole < ProjectRole.Owner)
                throw new ValidationException("Only an owner can remove another owner.");
            await OwnerRules.EnsureAnotherOwnerAsync(_db, projectId, memberId);
        }

        _db.ProjectMembers.Remove(member);
        await _db.SaveChangesAsync();
    }
}
