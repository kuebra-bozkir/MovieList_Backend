using Microsoft.EntityFrameworkCore;
using MovieListApp.Api.Data;
using MovieListApp.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=movielists.db"));

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

var api = app.MapGroup("/api");

// GET /api/lists
api.MapGet("/lists", async (AppDbContext db) =>
{
    var lists = await db.MovieLists
        .Include(l => l.Movies)
        .ToListAsync();

    return lists.Select(l => ToResponse(l));
});

// GET /api/lists/{id}
api.MapGet("/lists/{id}", async (string id, AppDbContext db) =>
{
    var list = await db.MovieLists
        .Include(l => l.Movies)
        .FirstOrDefaultAsync(l => l.Id == id);

    return list is null ? Results.NotFound() : Results.Ok(ToResponse(list));
});

// POST /api/lists
api.MapPost("/lists", async (CreateListRequest req, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(req.Name))
        return Results.BadRequest("Name is required.");

    var list = new MovieListEntity { Name = req.Name.Trim() };
    db.MovieLists.Add(list);
    await db.SaveChangesAsync();

    return Results.Created($"/api/lists/{list.Id}", ToResponse(list));
});

// DELETE /api/lists/{id}
api.MapDelete("/lists/{id}", async (string id, AppDbContext db) =>
{
    var list = await db.MovieLists
        .Include(l => l.Movies)
        .FirstOrDefaultAsync(l => l.Id == id);
    if (list is null) return Results.NotFound();

    db.MovieLists.Remove(list);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

// POST /api/lists/{id}/movies
api.MapPost("/lists/{id}/movies", async (string id, AddMovieRequest req, AppDbContext db) =>
{
    var list = await db.MovieLists.FindAsync(id);
    if (list is null) return Results.NotFound();

    var movie = new SavedMovieEntity
    {
        ListId = id,
        ImdbId = req.ImdbId,
        Title = req.Title,
        Year = req.Year,
        Poster = req.Poster,
        Type = req.Type,
        UserRating = req.UserRating,
        UserNote = req.UserNote,
    };

    db.SavedMovies.Add(movie);
    await db.SaveChangesAsync();

    return Results.Created(
        $"/api/lists/{id}/movies/{req.ImdbId}",
        ToMovieResponse(movie));
});

// DELETE /api/lists/{id}/movies/{imdbId}
api.MapDelete("/lists/{id}/movies/{imdbId}", async (string id, string imdbId, AppDbContext db) =>
{
    var movie = await db.SavedMovies
        .FirstOrDefaultAsync(m => m.ListId == id && m.ImdbId == imdbId);

    if (movie is null) return Results.NotFound();

    db.SavedMovies.Remove(movie);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();

static MovieListResponse ToResponse(MovieListEntity l) => new(
    l.Id, l.Name, l.Movies.Count,
    l.Movies.Select(ToMovieResponse).ToList());

static MovieResponse ToMovieResponse(SavedMovieEntity m) => new(
    m.ImdbId, m.Title, m.Year, m.Poster, m.Type, m.UserRating, m.UserNote);

public partial class Program { }
