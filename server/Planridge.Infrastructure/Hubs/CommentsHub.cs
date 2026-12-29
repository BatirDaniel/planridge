using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Planridge.Domain.Access;
using Planridge.Infrastructure.Persistence;

namespace Planridge.Infrastructure.Hubs;

[Authorize]
public class CommentsHub : Hub
{
    private readonly AppDbContext _db;
    private readonly IProjectAccess _access;

    public CommentsHub(AppDbContext db, IProjectAccess access)
    {
        _db = db;
        _access = access;
    }

    public static string GroupName(Guid workPackageId) => $"wp-{workPackageId}";

    /// <summary>Subscribes the caller to live comments, provided they can see the work package's project.</summary>
    public async Task JoinWorkPackage(Guid workPackageId)
    {
        var projectId = await _db.WorkPackages.Where(w => w.Id == workPackageId)
            .Select(w => (Guid?)w.ProjectId).FirstOrDefaultAsync();
        var claim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier) ?? Context.User?.FindFirstValue("sub");
        if (projectId == null || !Guid.TryParse(claim, out var userId) || !await _access.IsMemberAsync(userId, projectId.Value))
            throw new HubException("Work package not found.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(workPackageId));
    }

    public async Task LeaveWorkPackage(Guid workPackageId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(workPackageId));
    }
}
