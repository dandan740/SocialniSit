using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SocialniSit.Domain.Entities;
using SocialniSit.Identity;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostDbContext(DbContextOptions<PostDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Post> Posts => Set<Post>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<Follow> Follows => Set<Follow>();

    public DbSet<Comment> Comments => Set<Comment>();

    public DbSet<PostLike> PostLikes => Set<PostLike>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(post => post.Id);
            entity.Property(post => post.UserId).HasMaxLength(255);
            entity.Property(post => post.Content).HasMaxLength(500).IsRequired();
            entity.Property(post => post.ImagePath).HasMaxLength(255);
            entity.Property(post => post.CreatedAtUtc).IsRequired();
            entity.HasOne(post => post.User)
                .WithMany()
                .HasForeignKey(post => post.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<UserProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);
            entity.Property(profile => profile.UserId).HasMaxLength(255).IsRequired();
            entity.HasIndex(profile => profile.UserId).IsUnique();
            entity.Property(profile => profile.DisplayName).HasMaxLength(60).IsRequired();
            entity.Property(profile => profile.Bio).HasMaxLength(300);
            entity.Property(profile => profile.City).HasMaxLength(80);
            entity.Property(profile => profile.AvatarPath).HasMaxLength(255);
            entity.Property(profile => profile.CreatedAtUtc).IsRequired();
            entity.HasOne(profile => profile.User)
                .WithOne()
                .HasForeignKey<UserProfile>(profile => profile.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Follow>(entity =>
        {
            entity.HasKey(follow => follow.Id);
            entity.Property(follow => follow.FollowerUserId).HasMaxLength(255).IsRequired();
            entity.Property(follow => follow.FollowedUserId).HasMaxLength(255).IsRequired();
            entity.HasIndex(follow => new { follow.FollowerUserId, follow.FollowedUserId }).IsUnique();
            entity.Property(follow => follow.CreatedAtUtc).IsRequired();
            entity.HasOne(follow => follow.Follower)
                .WithMany()
                .HasForeignKey(follow => follow.FollowerUserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(follow => follow.Followed)
                .WithMany()
                .HasForeignKey(follow => follow.FollowedUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(comment => comment.Id);
            entity.Property(comment => comment.UserId).HasMaxLength(255);
            entity.Property(comment => comment.Content).HasMaxLength(1000).IsRequired();
            entity.Property(comment => comment.CreatedAtUtc).IsRequired();
            entity.HasIndex(comment => new { comment.PostId, comment.CreatedAtUtc });
            entity.HasOne(comment => comment.Post)
                .WithMany(post => post.Comments)
                .HasForeignKey(comment => comment.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(comment => comment.User)
                .WithMany()
                .HasForeignKey(comment => comment.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<PostLike>(entity =>
        {
            entity.HasKey(like => like.Id);
            entity.Property(like => like.UserId).HasMaxLength(255);
            entity.Property(like => like.CreatedAtUtc).IsRequired();
            entity.HasIndex(like => new { like.PostId, like.UserId }).IsUnique();
            entity.HasOne(like => like.Post)
                .WithMany(post => post.Likes)
                .HasForeignKey(like => like.PostId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(like => like.User)
                .WithMany()
                .HasForeignKey(like => like.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
