using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieListApp.Api.Data;
using MovieListApp.Api.Models;
using System.Net;
using System.Net.Http.Json;

namespace MovieListApp.Tests.Api;

public class MovieListApiTests : IDisposable
{
    private readonly HttpClient _client;
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> _factory;

    public MovieListApiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                services.AddDbContext<AppDbContext>(opts =>
                    opts.UseSqlite($"Data Source={_dbPath}"));
            });
        });

        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _factory.Dispose();
        if (File.Exists(_dbPath)) File.Delete(_dbPath);
    }

    [Fact]
    public async Task GetLists_ReturnsEmptyArray_WhenNoneExist()
    {
        var response = await _client.GetAsync("/api/lists");
        response.EnsureSuccessStatusCode();
        var lists = await response.Content.ReadFromJsonAsync<MovieListResponse[]>();
        Assert.NotNull(lists);
        Assert.Empty(lists);
    }

    [Fact]
    public async Task CreateList_ReturnsCreated_WithCorrectData()
    {
        var response = await _client.PostAsJsonAsync("/api/lists", new { name = "Favourites" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var list = await response.Content.ReadFromJsonAsync<MovieListResponse>();
        Assert.NotNull(list);
        Assert.Equal("Favourites", list.Name);
        Assert.Equal(0, list.MovieCount);
        Assert.NotEmpty(list.Id);
    }

    [Fact]
    public async Task CreateList_ReturnsBadRequest_WhenNameIsEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/lists", new { name = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetList_ReturnsNotFound_ForUnknownId()
    {
        var response = await _client.GetAsync("/api/lists/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteList_ReturnsNoContent_AndRemovesList()
    {
        var created = await _client.PostAsJsonAsync("/api/lists", new { name = "To Delete" });
        var list = await created.Content.ReadFromJsonAsync<MovieListResponse>();
        Assert.NotNull(list);

        var deleteResponse = await _client.DeleteAsync($"/api/lists/{list.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/lists/{list.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task AddMovie_ReturnsCreated_AndMovieAppearsInList()
    {
        var created = await _client.PostAsJsonAsync("/api/lists", new { name = "Watchlist" });
        var list = await created.Content.ReadFromJsonAsync<MovieListResponse>();
        Assert.NotNull(list);

        var movie = new AddMovieRequest(
            ImdbId: "tt1375666",
            Title: "Inception",
            Year: "2010",
            Poster: "https://example.com/poster.jpg",
            Type: "movie",
            UserRating: 9,
            UserNote: "Mind-bending");

        var addResponse = await _client.PostAsJsonAsync($"/api/lists/{list.Id}/movies", movie);
        Assert.Equal(HttpStatusCode.Created, addResponse.StatusCode);

        var updatedList = await _client.GetFromJsonAsync<MovieListResponse>($"/api/lists/{list.Id}");
        Assert.NotNull(updatedList);
        Assert.Equal(1, updatedList.MovieCount);
        Assert.Equal("Inception", updatedList.Movies[0].Title);
        Assert.Equal(9, updatedList.Movies[0].UserRating);
    }

    [Fact]
    public async Task RemoveMovie_ReturnsNoContent_AndMovieIsGone()
    {
        var created = await _client.PostAsJsonAsync("/api/lists", new { name = "Test" });
        var list = await created.Content.ReadFromJsonAsync<MovieListResponse>();
        Assert.NotNull(list);

        var movie = new AddMovieRequest("tt0110912", "Pulp Fiction", "1994",
            "", "movie", 10, "Classic");
        await _client.PostAsJsonAsync($"/api/lists/{list.Id}/movies", movie);

        var removeResponse = await _client.DeleteAsync($"/api/lists/{list.Id}/movies/tt0110912");
        Assert.Equal(HttpStatusCode.NoContent, removeResponse.StatusCode);

        var updatedList = await _client.GetFromJsonAsync<MovieListResponse>($"/api/lists/{list.Id}");
        Assert.NotNull(updatedList);
        Assert.Equal(0, updatedList.MovieCount);
    }

    [Fact]
    public async Task AddMovie_ReturnsNotFound_ForUnknownList()
    {
        var movie = new AddMovieRequest("tt1375666", "Inception", "2010", "", "movie", null, "");
        var response = await _client.PostAsJsonAsync("/api/lists/nonexistent/movies", movie);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteList_CascadesMovies()
    {
        var created = await _client.PostAsJsonAsync("/api/lists", new { name = "Cascade Test" });
        var list = await created.Content.ReadFromJsonAsync<MovieListResponse>();
        Assert.NotNull(list);

        var movie = new AddMovieRequest("tt0816692", "Interstellar", "2014", "", "movie", 8, "");
        await _client.PostAsJsonAsync($"/api/lists/{list.Id}/movies", movie);

        await _client.DeleteAsync($"/api/lists/{list.Id}");

        var getResponse = await _client.GetAsync($"/api/lists/{list.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
