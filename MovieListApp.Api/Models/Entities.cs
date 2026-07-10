namespace MovieListApp.Api.Models;

public class MovieListEntity
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public List<SavedMovieEntity> Movies { get; set; } = [];
}

public class SavedMovieEntity
{
    public int Id { get; set; }
    public string ListId { get; set; } = string.Empty;
    public MovieListEntity List { get; set; } = null!;
    public string ImdbId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public string Poster { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int? UserRating { get; set; }
    public string UserNote { get; set; } = string.Empty;
}
