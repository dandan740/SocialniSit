using Microsoft.EntityFrameworkCore;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Infrastructure.Persistence;

public sealed class PostDbContext(DbContextOptions<PostDbContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(post => post.Id);
            entity.Property(post => post.Content).HasMaxLength(500).IsRequired();
            entity.Property(post => post.ImagePath).HasMaxLength(255);
            entity.Property(post => post.CreatedAtUtc).IsRequired();
        });
    }
}
