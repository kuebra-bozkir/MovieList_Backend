using Microsoft.EntityFrameworkCore;
using MovieListApp.Api.Models;

namespace MovieListApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<MovieListEntity> MovieLists => Set<MovieListEntity>();
    public DbSet<SavedMovieEntity> SavedMovies => Set<SavedMovieEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MovieListEntity>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.Name).IsRequired();
            e.HasMany(l => l.Movies)
             .WithOne(m => m.List)
             .HasForeignKey(m => m.ListId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SavedMovieEntity>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.ListId).IsRequired();
            e.Property(m => m.ImdbId).IsRequired();
        });
    }
}
