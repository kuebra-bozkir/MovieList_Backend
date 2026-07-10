using MovieListApp.Models;

namespace MovieListApp.Services;

public interface IMovieStorageService
{
    Task<List<MovieList>> LoadListsAsync();
    Task InsertListAsync(MovieList list);
    Task DeleteListAsync(string listId);
    Task AddMovieAsync(string listId, SavedMovie movie);
    Task RemoveMovieAsync(string listId, string imdbId);
}
