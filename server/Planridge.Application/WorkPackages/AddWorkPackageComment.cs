using Planridge.Application.Common;
using Planridge.Application.Dtos;
using Planridge.Infrastructure.Hubs;
using Planridge.Infrastructure.Persistence;
using Planridge.Infrastructure.Persistence.Entities;
using Planridge.Infrastructure.Services;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.WorkPackages;

/// <summary>
/// Adds a comment, pushes it live to everyone viewing the work package (SignalR), and notifies the
/// author + assignees ("newComment") separately from anyone @mentioned ("mentioned") — a mentioned
/// recipient gets only the mention notification, not both.
/// </summary>
public class AddWorkPackageComment
{
    private readonly AppDbContext _db;
    private readonly IHubContext<CommentsHub> _hub;
    private readonly NotificationService _notifications;

    public AddWorkPackageComment(AppDbContext db, IHubContext<CommentsHub> hub, NotificationService notifications)
    {
        _db = db;
        _hub = hub;
        _notifications = notifications;
    }

    /// <exception cref="NotFoundException">No such work package in this project.</exception>
    /// <exception cref="ValidationException">Both the text and the image are empty.</exception>
    public async Task<CommentDto> Handle(Guid projectId, Guid workPackageId, Guid authorId, CreateCommentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Text) && string.IsNullOrWhiteSpace(dto.ImageUrl))
            throw new ValidationException("The message cannot be empty.");

        var wp = await _db.WorkPackages.Include(w => w.Assignees)
            .FirstOrDefaultAsync(w => w.Id == workPackageId && w.ProjectId == projectId)
            ?? throw new NotFoundException();
        var memberIds = await _db.ProjectMembers.Where(m => m.ProjectId == projectId).Select(m => m.UserId).ToListAsync();

        var comment = new Comment
        {
            WorkPackageId = workPackageId,
            AuthorId = authorId,
            Text = dto.Text ?? string.Empty,
            ImageUrl = dto.ImageUrl,
            MentionedUserIds = WorkPackageMapper.SerializeMentions(dto.MentionedUserIds?.Intersect(memberIds).ToList()),
        };
        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        comment.Author = await _db.Users.FindAsync(authorId);
        var result = WorkPackageMapper.ToCommentDto(comment);

        await _hub.Clients.Group(CommentsHub.GroupName(workPackageId)).SendAsync("ReceiveComment", result);

        var mentioned = WorkPackageMapper.ParseMentions(comment.MentionedUserIds);
        var recipients = wp.Assignees.Select(a => a.UserId).Append(wp.AuthorId).Except(mentioned);

        await _notifications.NotifyManyAsync(
            recipients, authorId, "newComment",
            $"{comment.Author?.FullName} commented",
            wp.Subject, projectId, wp.Id);

        await _notifications.NotifyManyAsync(
            mentioned, authorId, "mentioned",
            $"{comment.Author?.FullName} mentioned you",
            wp.Subject, projectId, wp.Id);

        return result;
    }
}
