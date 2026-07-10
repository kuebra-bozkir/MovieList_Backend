using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieListApp.Models;
using MovieListApp.Services;

namespace MovieListApp.ViewModels;

[QueryProperty(nameof(MovieList), "MovieList")]
public partial class MovieListViewModel : BaseViewModel
{
    private readonly IMovieStorageService _storage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageTitle))]
    private MovieList? _movieList;

    public string PageTitle => MovieList?.Name ?? "My List";

    public ObservableCollection<SavedMovie> Movies { get; } = [];

    public MovieListViewModel(IMovieStorageService storage)
    {
        _storage = storage;
    }

    partial void OnMovieListChanged(MovieList? value)
    {
        Movies.Clear();
        if (value is null) return;
        foreach (var m in value.Movies)
            Movies.Add(m);
    }

    [RelayCommand]
    private async Task RemoveMovieAsync(SavedMovie movie)
    {
        if (MovieList is null) return;
        await _storage.RemoveMovieAsync(MovieList.Id, movie.ImdbId);
        MovieList.Movies.Remove(movie);
        Movies.Remove(movie);
    }

    [RelayCommand]
    private async Task GoToDetailAsync(SavedMovie movie)
    {
        if (movie is null) return;
        var searchResult = new SearchResult
        {
            ImdbId = movie.ImdbId,
            Title = movie.Title,
            Year = movie.Year,
            Poster = movie.Poster,
            Type = movie.Type,
        };
        await Shell.Current.GoToAsync("detail", new Dictionary<string, object>
        {
            ["Movie"] = searchResult
        });
    }
}
