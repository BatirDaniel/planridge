using Planridge.Application.Common;
using Planridge.Application.Dtos;
using Planridge.Infrastructure.Persistence;
using Planridge.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Planridge.Application.WorkPackages;

/// <summary>Logs time spent on a work package.</summary>
public class AddWorkPackageTimeEntry
{
    private readonly AppDbContext _db;

    public AddWorkPackageTimeEntry(AppDbContext db) => _db = db;

    /// <exception cref="NotFoundException">No such work package in this project.</exception>
    /// <exception cref="ValidationException">Hours is zero or negative.</exception>
    public async Task<TimeEntryDto> Handle(Guid projectId, Guid workPackageId, Guid userId, CreateTimeEntryDto dto)
    {
        if (dto.Hours <= 0)
            throw new ValidationException("Hours must be greater than zero.");

        var wp = await _db.WorkPackages.FirstOrDefaultAsync(w => w.Id == workPackageId && w.ProjectId == projectId)
            ?? throw new NotFoundException();

        var entry = new TimeEntry { WorkPackageId = workPackageId, UserId = userId, Hours = dto.Hours, SpentOn = dto.SpentOn, Comment = dto.Comment };
        _db.TimeEntries.Add(entry);
        await _db.SaveChangesAsync();

        var user = await _db.Users.FindAsync(userId);
        return new TimeEntryDto(entry.Id, workPackageId, wp.Subject, userId, user!.FullName, entry.Hours, entry.SpentOn, entry.Comment, entry.CreatedAt);
    }
}
