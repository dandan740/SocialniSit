using Microsoft.EntityFrameworkCore;
using SocialniSit.Domain.Entities;
using SocialniSit.Identity;
using SocialniSit.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace SocialniSit.Infrastructure.Tests;

public sealed class PostgreSqlFactAttribute : FactAttribute
{
    public PostgreSqlFactAttribute()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable("SOCIALNISIT_RUN_POSTGRES_TESTS"), "1", StringComparison.Ordinal))
        {
            Skip = "Set SOCIALNISIT_RUN_POSTGRES_TESTS=1 to run Docker-backed PostgreSQL integration tests.";
        }
    }
}

public sealed class PostgreSqlDataLayerTests
{
    [PostgreSqlFact]
    public async Task MigrationsAndPostRepositoryWorkAgainstPostgreSql()
    {
        await using var postgres = new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("socialnisit_tests")
            .WithUsername("postgres")
            .WithPassword("socialnisit_test_password")
            .Build();
        await postgres.StartAsync();

        var options = new DbContextOptionsBuilder<PostDbContext>()
            .UseNpgsql(postgres.GetConnectionString())
            .Options;

        await using var dbContext = new PostDbContext(options);
        await dbContext.Database.MigrateAsync();
        dbContext.Users.Add(new ApplicationUser
        {
            Id = "integration-user",
            UserName = "integration-user",
            NormalizedUserName = "INTEGRATION-USER",
            Email = "integration@example.test",
            NormalizedEmail = "INTEGRATION@EXAMPLE.TEST"
        });
        await dbContext.SaveChangesAsync();

        var repository = new PostRepository(dbContext);
        var post = new Post("integration-user", "Post from integration test");
        await repository.AddAsync(post);

        var postItem = Assert.Single(await repository.GetLatestAsync());
        Assert.Equal("Post from integration test", postItem.Content);
        Assert.Equal("integration-user", postItem.AuthorUserName);

        var commentRepository = new CommentRepository(dbContext);
        await commentRepository.AddAsync(new Comment(post.Id, "integration-user", "A test comment"));
        var commentItem = Assert.Single(await commentRepository.GetByPostIdsAsync([post.Id]));
        Assert.Equal("A test comment", commentItem.Content);
        Assert.Equal("integration-user", commentItem.AuthorUserName);

        var likeRepository = new PostLikeRepository(dbContext);
        await likeRepository.AddAsync(new PostLike(post.Id, "integration-user"));
        var likeSummary = Assert.Single(await likeRepository.GetSummariesAsync([post.Id], "integration-user"));
        Assert.Equal(1, likeSummary.LikeCount);
        Assert.True(likeSummary.IsLikedByCurrentUser);

        var user = await dbContext.Users.SingleAsync(user => user.Id == "integration-user");
        dbContext.Users.Remove(user);
        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();

        var persistedPost = await dbContext.Posts.SingleAsync(post => post.Id == postItem.Id);
        Assert.Null(persistedPost.UserId);
        var persistedComment = await dbContext.Comments.SingleAsync();
        Assert.Null(persistedComment.UserId);
        var persistedLike = await dbContext.PostLikes.SingleAsync();
        Assert.Null(persistedLike.UserId);
    }
}
