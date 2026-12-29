using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Planridge.Infrastructure.Persistence;

namespace Planridge.Tests;

public class ApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public ApiTests(ApiFixture api) => _api = api;

    [Fact]
    public async Task Health_reports_a_reachable_database() =>
        Assert.Equal("Healthy", await _api.CreateClient().GetStringAsync("/health"));

    [Fact]
    public async Task Anonymous_requests_are_rejected() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await _api.CreateClient().GetAsync("/api/projects")).StatusCode);

    [Fact]
    public async Task Signing_out_revokes_the_token()
    {
        var user = await _api.SignUp("ana");
        Assert.Equal(HttpStatusCode.NoContent, (await user.Client.PostAsync("/api/auth/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await user.Client.GetAsync("/api/projects")).StatusCode);
    }

    [Fact]
    public async Task Outsiders_cannot_reach_a_project()
    {
        await _api.SignUp("admin"); // the first account is a workspace admin and can see everything
        var owner = await _api.SignUp("owner");
        var outsider = await _api.SignUp("outsider");
        var project = await owner.CreateProject();
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.Client.GetAsync($"{project}/work-packages")).StatusCode);
    }

    [Fact]
    public async Task A_task_is_not_reachable_through_another_project()
    {
        await _api.SignUp("admin");
        var owner = await _api.SignUp("owner");
        var outsider = await _api.SignUp("outsider");
        var id = (await owner.CreateTask(await owner.CreateProject(), "Private")).GetProperty("id").GetGuid();
        var ownerProject = (await owner.Get("/api/projects"))[0].GetProperty("id").GetGuid();
        await owner.Post($"/api/projects/{ownerProject}/work-packages/{id}/comments", new { text = "Secret" });

        var other = await outsider.CreateProject();
        Assert.Equal(0, (await outsider.Get($"{other}/work-packages/{id}/comments")).GetArrayLength());
        var comment = await outsider.Client.PostAsJsonAsync($"{other}/work-packages/{id}/comments", new { text = "Hi" });
        var time = await outsider.Client.PostAsJsonAsync($"{other}/work-packages/{id}/time-entries", new { hours = 1, spentOn = "2026-01-01" });
        Assert.Equal(HttpStatusCode.NotFound, comment.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, time.StatusCode);
    }

    [Fact]
    public async Task A_project_admin_cannot_take_over_ownership()
    {
        await _api.SignUp("admin");
        var owner = await _api.SignUp("owner");
        var admin = await _api.SignUp("projectadmin");
        var project = await owner.CreateProject();
        var adminMember = (await owner.Post($"{project}/members", new { email = admin.Email, role = 2 })).GetProperty("id").GetGuid();
        var ownerMember = (await owner.Get($"{project}/members")).EnumerateArray()
            .Single(m => m.GetProperty("userId").GetGuid() == owner.Id).GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.BadRequest, (await admin.Client.PutAsJsonAsync($"{project}/members/{adminMember}", new { role = 3 })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.Client.DeleteAsync($"{project}/members/{ownerMember}")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await owner.Client.DeleteAsync($"{project}/members/{ownerMember}")).StatusCode);
    }

    [Fact]
    public async Task Only_members_can_be_assigned()
    {
        await _api.SignUp("admin");
        var owner = await _api.SignUp("owner");
        var outsider = await _api.SignUp("outsider");
        var task = await owner.CreateTask(await owner.CreateProject(), "Task", assigneeIds: [owner.Id, outsider.Id]);
        Assert.Equal(owner.Id, Assert.Single(task.GetProperty("assignees").EnumerateArray()).GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task A_task_cannot_become_its_own_ancestor()
    {
        var user = await _api.SignUp("owner");
        var project = await user.CreateProject();
        var parent = (await user.CreateTask(project, "Parent")).GetProperty("id").GetGuid();
        var child = (await user.CreateTask(project, "Child", parent)).GetProperty("id").GetGuid();
        var response = await user.Client.PutAsJsonAsync($"{project}/work-packages/{parent}",
            new { subject = "Parent", type = 0, status = 0, priority = 1, parentId = child, percentDone = 0 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Tasks_and_projects_with_linked_rows_can_be_deleted()
    {
        var owner = await _api.SignUp("owner");
        var member = await _api.SignUp("member");
        var project = await owner.CreateProject();
        await owner.Post($"{project}/members", new { email = member.Email, role = 1 });
        var parent = (await owner.CreateTask(project, "Parent", assigneeIds: [member.Id])).GetProperty("id").GetGuid();
        var child = (await owner.CreateTask(project, "Child", parent, [member.Id])).GetProperty("id").GetGuid();
        await owner.CreateTask(project, "Grandchild", child);

        Assert.Equal(HttpStatusCode.NoContent, (await owner.Client.DeleteAsync($"{project}/work-packages/{parent}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await owner.Client.DeleteAsync(project)).StatusCode);
    }

    [Fact]
    public async Task Overview_counts_only_my_open_tasks()
    {
        var owner = await _api.SignUp("owner");
        var project = await owner.CreateProject();
        await owner.CreateTask(project, "Late", assigneeIds: [owner.Id], dueDate: "2026-03-01");
        await owner.CreateTask(project, "Soon", assigneeIds: [owner.Id], dueDate: "2026-03-12");
        await owner.CreateTask(project, "Someone else's");

        var overview = await owner.Get("/api/overview?today=2026-03-10");
        Assert.Equal(2, overview.GetProperty("openTasks").GetInt32());
        Assert.Equal(1, overview.GetProperty("overdueTasks").GetInt32());
        Assert.Equal(1, overview.GetProperty("dueThisWeek").GetInt32());
        Assert.Equal("Late", overview.GetProperty("nextTasks")[0].GetProperty("subject").GetString());
    }

    [Fact]
    public async Task Search_finds_my_tasks_and_escapes_wildcards()
    {
        var owner = await _api.SignUp("owner");
        var outsider = await _api.SignUp("outsider");
        await owner.CreateTask(await owner.CreateProject(), "Reach 100% coverage");

        Assert.Equal(1, (await owner.Get("/api/search?q=100%25")).GetProperty("tasks").GetArrayLength());
        Assert.Equal(0, (await owner.Get("/api/search?q=%25%25")).GetProperty("tasks").GetArrayLength());
        Assert.Equal(0, (await outsider.Get("/api/search?q=coverage")).GetProperty("tasks").GetArrayLength());
    }

    [Fact]
    public void Sql_server_migrations_match_the_model()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer("Server=unused").Options;
        using var db = new AppDbContext(options);
        Assert.False(db.Database.HasPendingModelChanges());
    }
}

public class RateLimitTests
{
    private class StrictApi : ApiFixture
    {
        protected override int AuthPerMinute => 3;
    }

    [Fact]
    public async Task Repeated_sign_in_attempts_are_throttled()
    {
        using var api = new StrictApi();
        var client = api.CreateClient();
        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
            statuses.Add((await client.PostAsJsonAsync("/api/auth/login", new { email = "a@example.com", password = "wrong" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, statuses[2]);
        Assert.Equal(HttpStatusCode.TooManyRequests, statuses[3]);
    }
}

public class DemoDataTests
{
    private class DemoApi : ApiFixture
    {
        public string Password { get; } = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.UseSetting("Demo:Password", Password);
        }
    }

    [Fact]
    public async Task Demo_accounts_exist_only_with_a_supplied_password()
    {
        using var api = new DemoApi();
        var response = await api.CreateClient().PostAsJsonAsync("/api/auth/login", new { email = "ana@planridge.example", password = api.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
