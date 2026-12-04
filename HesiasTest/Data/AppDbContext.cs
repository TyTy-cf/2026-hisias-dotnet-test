using HesiasTest.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace HesiasTest.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Gamer> Gamers => Set<Gamer>();
    public DbSet<Moderator> Moderators => Set<Moderator>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Publisher> Publishers => Set<Publisher>();
    public DbSet<BusinessModel> BusinessModels => Set<BusinessModel>();
    public DbSet<Classification> Classifications => Set<Classification>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateOnly>().HaveConversion<DateOnlyConverter>();
        configurationBuilder.Properties<DateOnly?>().HaveConversion<DateOnlyConverter>();
    }

    private sealed class DateOnlyConverter() : ValueConverter<DateOnly, DateTime>(
        d => d.ToDateTime(TimeOnly.MinValue),
        dt => DateOnly.FromDateTime(dt));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureNamedEntity<BusinessModel>(modelBuilder, "business_model");
        ConfigureNamedEntity<Classification>(modelBuilder, "classification");
        ConfigureNamedEntity<Genre>(modelBuilder, "genre");
        ConfigureNamedEntity<Platform>(modelBuilder, "platform");
        ConfigureNamedEntity<Publisher>(modelBuilder, "publisher");

        modelBuilder.Entity<Game>(game =>
        {
            game.ToTable("game");
            game.Property(g => g.Id).HasColumnName("id");
            game.Property(g => g.Name).HasColumnName("name").HasMaxLength(255);
            game.Property(g => g.Description).HasColumnName("description");
            game.Property(g => g.Image).HasColumnName("image").HasMaxLength(255);
            game.Property(g => g.PublishedAt).HasColumnName("published_at");
            game.Property(g => g.Slug).HasColumnName("slug").HasMaxLength(255);
            game.Property(g => g.BusinessModelId).HasColumnName("business_model_id");
            game.Property(g => g.ClassificationId).HasColumnName("classification_id");
            game.Property(g => g.GenreId).HasColumnName("genre_id");
            game.Property(g => g.PublisherId).HasColumnName("publisher_id");
            game.Property(g => g.ModeratorId).HasColumnName("moderator_id");

            game.HasOne(g => g.BusinessModel).WithMany(b => b.Games).HasForeignKey(g => g.BusinessModelId);
            game.HasOne(g => g.Classification).WithMany(c => c.Games).HasForeignKey(g => g.ClassificationId);
            game.HasOne(g => g.Genre).WithMany(g => g.Games).HasForeignKey(g => g.GenreId);
            game.HasOne(g => g.Publisher).WithMany(p => p.Games).HasForeignKey(g => g.PublisherId);
            game.HasOne(g => g.Moderator).WithMany().HasForeignKey(g => g.ModeratorId)
                .OnDelete(DeleteBehavior.Restrict);

            game.HasMany(g => g.Platforms)
                .WithMany(p => p.Games)
                .UsingEntity<Dictionary<string, object>>(
                    "game_platforms",
                    right => right.HasOne<Platform>().WithMany().HasForeignKey("platforms_id"),
                    left => left.HasOne<Game>().WithMany().HasForeignKey("games_id"),
                    join => join.HasKey("games_id", "platforms_id"));
        });

        modelBuilder.Entity<Review>(review =>
        {
            review.ToTable("review");
            review.Property(r => r.Id).HasColumnName("id");
            review.Property(r => r.Description).HasColumnName("description");
            review.Property(r => r.Rating).HasColumnName("rating");
            review.Property(r => r.CreatedAt).HasColumnName("created_at");
            review.Property(r => r.ModeratedAt).HasColumnName("moderated_at");
            review.Property(r => r.GameId).HasColumnName("game_id");
            review.Property(r => r.GamerId).HasColumnName("gamer_id");
            review.Property(r => r.ModeratorId).HasColumnName("moderator_id");
            review.Ignore(r => r.IsModerated);

            review.HasOne(r => r.Game).WithMany(g => g.Reviews).HasForeignKey(r => r.GameId);
            review.HasOne(r => r.Gamer).WithMany(g => g.Reviews).HasForeignKey(r => r.GamerId)
                .OnDelete(DeleteBehavior.Restrict);
            review.HasOne(r => r.Moderator).WithMany().HasForeignKey(r => r.ModeratorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(user =>
        {
            user.ToTable("user");
            user.Property(u => u.Id).HasColumnName("id");
            user.Property(u => u.Email).HasColumnName("email").HasMaxLength(255);
            user.Property(u => u.Nickname).HasColumnName("nickname").HasMaxLength(255);
            user.Property(u => u.Password).HasColumnName("password").HasMaxLength(255);
            user.Property(u => u.Uuid).HasColumnName("uuid").HasMaxLength(255);

            user.HasDiscriminator<string>("type")
                .HasValue<Gamer>("GAMER")
                .HasValue<Moderator>("MODERATOR");
            user.Property<string>("type").HasMaxLength(31);
        });

        modelBuilder.Entity<Gamer>().Property(g => g.BirthAt).HasColumnName("birth_at");
        modelBuilder.Entity<Moderator>().Property(m => m.PhoneNumber).HasColumnName("phone_number").HasMaxLength(255);
    }

    private static void ConfigureNamedEntity<T>(ModelBuilder modelBuilder, string table) where T : NamedEntity
    {
        modelBuilder.Entity<T>(entity =>
        {
            entity.ToTable(table);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.Slug).HasColumnName("slug").HasMaxLength(255);
        });
    }
}
