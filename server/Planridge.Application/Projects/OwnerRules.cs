using Microsoft.EntityFrameworkCore;
using Planridge.Application.Common;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence;

namespace Planridge.Application.Projects;

internal static class OwnerRules
{
    /// <exception cref="ValidationException">The given member is the project's last Owner.</exception>
    public static async Task EnsureAnotherOwnerAsync(AppDbContext db, Guid projectId, Guid memberId)
    {
        if (!await db.ProjectMembers.AnyAsync(m => m.ProjectId == projectId && m.Id != memberId && m.Role == ProjectRole.Owner))
            throw new ValidationException("A project needs at least one owner.");
    }
}
