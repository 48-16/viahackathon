
using InterestMatch.Api.Models.Sql;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Interest> Interests => Set<Interest>();
    public DbSet<UserInterest> UserInterests => Set<UserInterest>();
    public DbSet<EventEntity> Events => Set<EventEntity>();
    public DbSet<EventInterest> EventInterests => Set<EventInterest>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<StoredMatch> StoredMatches => Set<StoredMatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.City).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Bio).HasMaxLength(600);
            entity.Property(x => x.AvatarUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Interest>(entity =>
        {
            entity.ToTable("interests");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.Slug).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Label).HasMaxLength(160).IsRequired();
            entity.Property(x => x.ParentSlug).HasMaxLength(120);
            entity.Property(x => x.Level).IsRequired();
            entity.Property(x => x.ManualSelectable).IsRequired();
            entity.Property(x => x.Inferable).IsRequired();
            entity.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UserInterest>(entity =>
        {
            entity.ToTable("user_interests");
            entity.HasKey(x => new { x.UserId, x.InterestId });
            entity.HasOne(x => x.User)
                .WithMany(x => x.UserInterests)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Interest)
                .WithMany(x => x.UserInterests)
                .HasForeignKey(x => x.InterestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EventEntity>(entity =>
        {
            entity.ToTable("events");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1200).IsRequired();
            entity.Property(x => x.City).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PhotoUrl).HasMaxLength(500);

            entity.HasOne(x => x.Creator)
                .WithMany()
                .HasForeignKey(x => x.CreatorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventInterest>(entity =>
        {
            entity.ToTable("event_interests");
            entity.HasKey(x => new { x.EventId, x.InterestId });
            entity.HasOne(x => x.Event)
                .WithMany(x => x.EventInterests)
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Interest)
                .WithMany(x => x.EventInterests)
                .HasForeignKey(x => x.InterestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.ToTable("event_registrations");
            entity.HasKey(x => new { x.EventId, x.UserId });
            entity.HasOne(x => x.Event)
                .WithMany(x => x.Registrations)
                .HasForeignKey(x => x.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<StoredMatch>(entity =>
        {
            entity.ToTable("stored_matches");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.SourceUserId, x.MatchedUserId }).IsUnique();
            entity.Property(x => x.Rank).IsRequired();
            entity.Property(x => x.Score);
            entity.Property(x => x.ReasonsJson).HasMaxLength(4000);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();

            entity.HasOne(x => x.SourceUser)
                .WithMany()
                .HasForeignKey(x => x.SourceUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.MatchedUser)
                .WithMany()
                .HasForeignKey(x => x.MatchedUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
