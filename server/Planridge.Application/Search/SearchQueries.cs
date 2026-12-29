using Microsoft.EntityFrameworkCore;
using Planridge.Domain.Enums;
using Planridge.Infrastructure.Persistence;

namespace Planridge.Application.Search;

public record SearchTaskDto(Guid Id, Guid ProjectId, string ProjectName, string ProjectIdentifier, int Sequence, string Subject, WorkPackageStatus Status);
public record SearchPageDto(Guid Id, Guid ProjectId, string ProjectName, string Title);
public record SearchResultDto(List<SearchTaskDto> Tasks, List<SearchPageDto> Pages);

/// <summary>Finds tasks and wiki pages by title in the projects the caller is a member of.</summary>
public class SearchQueries
{
    private const int MinLength = 2;
    private const int MaxPerGroup = 8;
    private readonly AppDbContext _db;

    public SearchQueries(AppDbContext db) => _db = db;

    public async Task<SearchResultDto> Find(Guid userId, string? query)
    {
        var term = query?.Trim() ?? string.Empty;
        if (term.Length < MinLength) return new SearchResultDto([], []);

        // Escape LIKE wildcards, so searching for "100%" looks for that text.
        var pattern = $"%{term.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[")}%";

        var tasks = await _db.WorkPackages
            .Where(w => w.Project!.Members.Any(m => m.UserId == userId) && EF.Functions.Like(w.Subject, pattern, "\\"))
            .OrderByDescending(w => w.UpdatedAt).Take(MaxPerGroup)
            .Select(w => new SearchTaskDto(w.Id, w.ProjectId, w.Project!.Name, w.Project.Identifier, w.Sequence, w.Subject, w.Status))
            .ToListAsync();

        var pages = await _db.WikiPages
            .Where(w => w.NodeType == WikiNodeType.Page && w.Project!.Members.Any(m => m.UserId == userId)
                && EF.Functions.Like(w.Title, pattern, "\\"))
            .OrderByDescending(w => w.UpdatedAt).Take(MaxPerGroup)
            .Select(w => new SearchPageDto(w.Id, w.ProjectId, w.Project!.Name, w.Title))
            .ToListAsync();

        return new SearchResultDto(tasks, pages);
    }
}
