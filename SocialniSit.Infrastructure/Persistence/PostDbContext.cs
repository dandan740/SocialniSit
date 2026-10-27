using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Identity;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostDbContext(DbContextOptions<PostDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Post> Posts => Set<Post>();

    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    public DbSet<Follow> Follows => Set<Follow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(post => post.Id);
            entity.Property(post => post.Content).HasMaxLength(500).IsRequired();
            entity.Property(post => post.ImagePath).HasMaxLength(255);
            entity.Property(post => post.CreatedAtUtc).IsRequired();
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
        });

        modelBuilder.Entity<Follow>(entity =>
        {
            entity.HasKey(follow => follow.Id);
            entity.Property(follow => follow.FollowerUserId).HasMaxLength(255).IsRequired();
            entity.Property(follow => follow.FollowedUserId).HasMaxLength(255).IsRequired();
            entity.HasIndex(follow => new { follow.FollowerUserId, follow.FollowedUserId }).IsUnique();
            entity.Property(follow => follow.CreatedAtUtc).IsRequired();
        });
    }
}
