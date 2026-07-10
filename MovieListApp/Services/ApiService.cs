using System.Net.Http.Json;
using MovieListApp.Models;

namespace MovieListApp.Services;

public class ApiService : IMovieStorageService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<MovieList>> LoadListsAsync()
    {
        var response = await _http.GetFromJsonAsync<List<ListResponse>>("/api/lists");
        return response?.Select(ToMovieList).ToList() ?? [];
    }

    public async Task InsertListAsync(MovieList list)
    {
        var response = await _http.PostAsJsonAsync("/api/lists", new { name = list.Name });
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<ListResponse>();
        if (created is not null)
            list.Id = created.Id;
    }

    public async Task DeleteListAsync(string listId)
    {
        await _http.DeleteAsync($"/api/lists/{listId}");
    }

    public async Task AddMovieAsync(string listId, SavedMovie movie)
    {
        var response = await _http.PostAsJsonAsync($"/api/lists/{listId}/movies", new
        {
            imdbId = movie.ImdbId,
            title = movie.Title,
            year = movie.Year,
            poster = movie.Poster,
            type = movie.Type,
            userRating = movie.UserRating,
            userNote = movie.UserNote,
        });
        response.EnsureSuccessStatusCode();
    }

    public async Task RemoveMovieAsync(string listId, string imdbId)
    {
        await _http.DeleteAsync($"/api/lists/{listId}/movies/{imdbId}");
    }

    private static MovieList ToMovieList(ListResponse r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Movies = r.Movies.Select(m => new SavedMovie
        {
            ImdbId = m.ImdbId,
            Title = m.Title,
            Year = m.Year,
            Poster = m.Poster,
            Type = m.Type,
            UserRating = m.UserRating,
            UserNote = m.UserNote,
        }).ToList(),
    };

    private record ListResponse(string Id, string Name, int MovieCount, List<MovieResponse> Movies);
    private record MovieResponse(string ImdbId, string Title, string Year, string Poster,
        string Type, int? UserRating, string UserNote);
}
