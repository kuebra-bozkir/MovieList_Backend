using SQLite;

namespace MovieListApp.Data;

[Table("movie_lists")]
public class MovieListRow
{
    [PrimaryKey]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
}

[Table("saved_movies")]
public class SavedMovieRow
{
    [PrimaryKey, AutoIncrement]
    public int RowId { get; set; }
    public string ListId { get; set; } = string.Empty;
    public string ImdbId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public string Poster { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int? UserRating { get; set; }
    public string UserNote { get; set; } = string.Empty;
}
