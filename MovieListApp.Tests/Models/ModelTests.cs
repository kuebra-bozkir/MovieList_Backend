using MovieListApp.Api.Models;

namespace MovieListApp.Tests.Models;

public class MovieListResponseTests
{
    [Fact]
    public void MovieCount_ReflectsNumberOfMovies()
    {
        var movies = new List<MovieResponse>
        {
            new("tt1", "Movie A", "2020", "", "movie", null, ""),
            new("tt2", "Movie B", "2021", "", "movie", 7, "Great"),
        };
        var list = new MovieListResponse("id-1", "My List", movies.Count, movies);

        Assert.Equal(2, list.MovieCount);
        Assert.Equal("My List", list.Name);
    }

    [Fact]
    public void EmptyMovieList_HasZeroMovieCount()
    {
        var list = new MovieListResponse("id-2", "Empty", 0, []);

        Assert.Equal(0, list.MovieCount);
        Assert.Empty(list.Movies);
    }

    [Fact]
    public void MovieResponse_PreservesAllFields()
    {
        var movie = new MovieResponse(
            ImdbId: "tt1375666",
            Title: "Inception",
            Year: "2010",
            Poster: "https://img.example.com/poster.jpg",
            Type: "movie",
            UserRating: 9,
            UserNote: "Mind-bending");

        Assert.Equal("tt1375666", movie.ImdbId);
        Assert.Equal("Inception", movie.Title);
        Assert.Equal("2010", movie.Year);
        Assert.Equal(9, movie.UserRating);
        Assert.Equal("Mind-bending", movie.UserNote);
    }

    [Fact]
    public void MovieResponse_AllowsNullRating()
    {
        var movie = new MovieResponse("tt1", "Unrated Film", "2023", "", "movie", null, "");

        Assert.Null(movie.UserRating);
    }
}

public class MovieListEntityTests
{
    [Fact]
    public void NewEntity_HasGeneratedId()
    {
        var entity = new MovieListEntity();
        Assert.NotEmpty(entity.Id);
    }

    [Fact]
    public void NewEntity_StartsWithEmptyMovieList()
    {
        var entity = new MovieListEntity { Name = "Test" };
        Assert.Empty(entity.Movies);
    }

    [Fact]
    public void SavedMovieEntity_CanHoldAllMovieData()
    {
        var movie = new SavedMovieEntity
        {
            ListId = "list-1",
            ImdbId = "tt0816692",
            Title = "Interstellar",
            Year = "2014",
            Poster = "https://img.example.com/interstellar.jpg",
            Type = "movie",
            UserRating = 10,
            UserNote = "Stunning visuals",
        };

        Assert.Equal("tt0816692", movie.ImdbId);
        Assert.Equal("Interstellar", movie.Title);
        Assert.Equal(10, movie.UserRating);
    }

    [Fact]
    public void CreateListRequest_StoresName()
    {
        var request = new CreateListRequest("Watchlist");
        Assert.Equal("Watchlist", request.Name);
    }

    [Fact]
    public void AddMovieRequest_StoresAllFields()
    {
        var request = new AddMovieRequest(
            "tt1", "Test Movie", "2024", "poster.jpg", "movie", 8, "Good film");

        Assert.Equal("tt1", request.ImdbId);
        Assert.Equal(8, request.UserRating);
    }
}
