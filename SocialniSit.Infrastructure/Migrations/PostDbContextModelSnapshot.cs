using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SocialniSit.Domain.Entities;
using SocialniSit.Infrastructure.Persistence;

namespace SocialniSit.Infrastructure.Migrations;

[DbContext(typeof(PostDbContext))]
public sealed class PostDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity<Post>(entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");
            entity.Property<string>("Content")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("TEXT");
            entity.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");
            entity.Property<string>("ImagePath")
                .HasMaxLength(255)
                .HasColumnType("TEXT");
            entity.HasKey("Id");
            entity.ToTable("Posts");
        });
    }
}
