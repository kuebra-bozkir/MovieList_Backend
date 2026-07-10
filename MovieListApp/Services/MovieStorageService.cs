using MovieListApp.Data;
using MovieListApp.Models;
using SQLite;

namespace MovieListApp.Services;

public class MovieStorageService : IMovieStorageService
{
    private readonly string _dbPath;
    private SQLiteAsyncConnection? _db;

    public MovieStorageService(string dbPath)
    {
        _dbPath = dbPath;
    }

    private async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db is not null) return _db;
        _db = new SQLiteAsyncConnection(_dbPath);
        await _db.CreateTableAsync<MovieListRow>();
        await _db.CreateTableAsync<SavedMovieRow>();
        return _db;
    }

    public async Task<List<MovieList>> LoadListsAsync()
    {
        var db = await GetDbAsync();
        var listRows = await db.Table<MovieListRow>().ToListAsync();
        var result = new List<MovieList>();

        foreach (var row in listRows)
        {
            var movieRows = await db.Table<SavedMovieRow>()
                .Where(m => m.ListId == row.Id)
                .ToListAsync();

            result.Add(new MovieList
            {
                Id = row.Id,
                Name = row.Name,
                Movies = movieRows.Select(ToMovie).ToList(),
            });
        }

        return result;
    }

    public async Task InsertListAsync(MovieList list)
    {
        var db = await GetDbAsync();
        await db.InsertAsync(new MovieListRow { Id = list.Id, Name = list.Name });
    }

    public async Task DeleteListAsync(string listId)
    {
        var db = await GetDbAsync();
        await db.DeleteAsync<MovieListRow>(listId);
        await db.ExecuteAsync(
            "DELETE FROM saved_movies WHERE ListId = ?", listId);
    }

    public async Task AddMovieAsync(string listId, SavedMovie movie)
    {
        var db = await GetDbAsync();
        await db.InsertAsync(new SavedMovieRow
        {
            ListId = listId,
            ImdbId = movie.ImdbId,
            Title = movie.Title,
            Year = movie.Year,
            Poster = movie.Poster,
            Type = movie.Type,
            UserRating = movie.UserRating,
            UserNote = movie.UserNote,
        });
    }

    public async Task RemoveMovieAsync(string listId, string imdbId)
    {
        var db = await GetDbAsync();
        await db.ExecuteAsync(
            "DELETE FROM saved_movies WHERE ListId = ? AND ImdbId = ?",
            listId, imdbId);
    }

    private static SavedMovie ToMovie(SavedMovieRow row) => new()
    {
        ImdbId = row.ImdbId,
        Title = row.Title,
        Year = row.Year,
        Poster = row.Poster,
        Type = row.Type,
        UserRating = row.UserRating,
        UserNote = row.UserNote,
    };
}
