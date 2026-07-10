using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MovieListApp.Models;
using MovieListApp.Services;

namespace MovieListApp.ViewModels;

public partial class ListsViewModel : BaseViewModel
{
    private readonly IMovieStorageService _storage;

    public ObservableCollection<MovieList> Lists { get; } = [];

    public ListsViewModel(IMovieStorageService storage)
    {
        _storage = storage;
    }

    public async Task LoadAsync()
    {
        var lists = await _storage.LoadListsAsync();
        Lists.Clear();
        foreach (var list in lists)
            Lists.Add(list);
    }

    [RelayCommand]
    private async Task CreateListAsync()
    {
        var name = await Shell.Current.DisplayPromptAsync(
            "New List",
            "Enter a name for your list:",
            placeholder: "e.g. Favourites");

        if (string.IsNullOrWhiteSpace(name)) return;

        var list = new MovieList { Name = name.Trim() };
        await _storage.InsertListAsync(list);
        Lists.Add(list);
    }

    [RelayCommand]
    private async Task DeleteListAsync(MovieList list)
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Delete List",
            $"Delete \"{list.Name}\"?",
            "Delete", "Cancel");

        if (!confirmed) return;

        await _storage.DeleteListAsync(list.Id);
        Lists.Remove(list);
    }

    [RelayCommand]
    private async Task GoToListAsync(MovieList list)
    {
        if (list is null) return;
        await Shell.Current.GoToAsync("movielist", new Dictionary<string, object>
        {
            ["MovieList"] = list
        });
    }
}
