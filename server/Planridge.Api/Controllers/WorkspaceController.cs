using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Planridge.Application.Overview;
using Planridge.Application.Search;

namespace Planridge.Api.Controllers;

/// <summary>Cross-project reads for the signed-in user: the overview page and quick search.</summary>
[ApiController]
[Authorize]
[Route("api")]
public class WorkspaceController : ControllerBase
{
    private readonly OverviewQueries _overview;
    private readonly SearchQueries _search;

    public WorkspaceController(OverviewQueries overview, SearchQueries search)
    {
        _overview = overview;
        _search = search;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<OverviewDto>> Overview([FromQuery] DateOnly? today) =>
        Ok(await _overview.Get(this.GetUserId(), today ?? DateOnly.FromDateTime(DateTime.UtcNow)));

    [HttpGet("search")]
    public async Task<ActionResult<SearchResultDto>> Search([FromQuery] string? q) =>
        Ok(await _search.Find(this.GetUserId(), q));
}
