using Planridge.Application.Common;
using Planridge.Application.Dtos;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.Projects;

/// <summary>Changes a member's role. The caller's Admin+ role must already be checked by the controller.</summary>
public class UpdateProjectMemberRole
{
    private readonly AppDbContext _db;

    public UpdateProjectMemberRole(AppDbContext db) => _db = db;

    /// <exception cref="NotFoundException">The member row doesn't exist on this project.</exception>
    /// <exception cref="ValidationException">Only an Owner can change ownership, and one Owner must remain.</exception>
    public async Task Handle(Guid projectId, Guid memberId, ProjectRole actorRole, UpdateMemberRoleDto dto)
    {
        var member = await _db.ProjectMembers.FirstOrDefaultAsync(m => m.Id == memberId && m.ProjectId == projectId)
            ?? throw new NotFoundException();

        if (actorRole < ProjectRole.Owner && (member.Role == ProjectRole.Owner || dto.Role == ProjectRole.Owner))
            throw new ValidationException("Only an owner can change project ownership.");
        if (member.Role == ProjectRole.Owner && dto.Role != ProjectRole.Owner)
            await OwnerRules.EnsureAnotherOwnerAsync(_db, projectId, memberId);

        member.Role = dto.Role;
        await _db.SaveChangesAsync();
    }
}
