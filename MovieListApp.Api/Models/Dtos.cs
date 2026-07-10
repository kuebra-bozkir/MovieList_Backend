namespace MovieListApp.Api.Models;

public record CreateListRequest(string Name);

public record AddMovieRequest(
    string ImdbId,
    string Title,
    string Year,
    string Poster,
    string Type,
    int? UserRating,
    string UserNote);

public record MovieListResponse(
    string Id,
    string Name,
    int MovieCount,
    List<MovieResponse> Movies);

public record MovieResponse(
    string ImdbId,
    string Title,
    string Year,
    string Poster,
    string Type,
    int? UserRating,
    string UserNote);
