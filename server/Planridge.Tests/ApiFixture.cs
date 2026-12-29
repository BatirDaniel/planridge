using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace Planridge.Tests;

/// <summary>Hosts the real API on a throwaway SQLite file.</summary>
public class ApiFixture : WebApplicationFactory<Program>
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"planridge-test-{Guid.NewGuid():N}.db");

    protected virtual int AuthPerMinute => 1000;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("Database:Provider", "Sqlite");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_file}");
        builder.UseSetting("RateLimiting:AuthPerMinute", AuthPerMinute.ToString());
    }

    /// <summary>Registers a new user and returns a client signed in as them.</summary>
    public async Task<TestUser> SignUp(string name)
    {
        var client = CreateClient();
        var email = $"{name}-{Guid.NewGuid():N}@example.com".ToLowerInvariant();
        var response = await client.PostAsJsonAsync("/api/auth/register", new { fullName = $"{name} Tester", email, password = Guid.NewGuid().ToString() });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return new TestUser(client, body.GetProperty("user").GetProperty("id").GetGuid(), email);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        File.Delete(_file);
    }
}

public record TestUser(HttpClient Client, Guid Id, string Email)
{
    public async Task<JsonElement> Post(string url, object body)
    {
        var response = await Client.PostAsJsonAsync(url, body);
        Assert.True(response.IsSuccessStatusCode, $"POST {url}: {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}");
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    public Task<JsonElement> Get(string url) => Client.GetFromJsonAsync<JsonElement>(url);

    public async Task<string> CreateProject() =>
        $"/api/projects/{(await Post("/api/projects", new { name = "Test", identifier = $"p-{Guid.NewGuid():N}", color = "#4f46e5" })).GetProperty("id").GetGuid()}";

    public Task<JsonElement> CreateTask(string project, string subject, Guid? parentId = null, Guid[]? assigneeIds = null, string? dueDate = null) =>
        Post($"{project}/work-packages", new { subject, type = 0, status = 0, priority = 1, parentId, assigneeIds, dueDate });
}
