using SocialniSit.Contracts.Accounts;
using SocialniSit.Contracts.PostLikes;
using SocialniSit.Contracts.Posts;

namespace SocialniSit.Application.PostLikes;

public sealed class PostLikeService(
    IPostLikeRepository likes,
    IPostRepository posts,
    IAdminUserService users) : IPostLikeService
{
    public async Task<IReadOnlyList<AdminPostLikeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await likes.GetAllAsync(cancellationToken);
        return all.Select(ToDto).ToList();
    }

    public Task<IReadOnlyList<PostLikeSummary>> GetSummariesAsync(IReadOnlyList<int> postIds, string? userId, CancellationToken cancellationToken = default)
    {
        return postIds.Count == 0
            ? Task.FromResult<IReadOnlyList<PostLikeSummary>>([])
            : likes.GetSummariesAsync(postIds, userId, cancellationToken);
    }

    public async Task<bool> ToggleAsync(int postId, string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        if (await posts.GetByIdAsync(postId, cancellationToken) is null)
        {
            return false;
        }

        var existing = await likes.GetByPostAndUserAsync(postId, userId, cancellationToken);
        if (existing is null)
        {
            await likes.AddAsync(new SocialniSit.Domain.Entities.PostLike(postId, userId), cancellationToken);
        }
        else
        {
            await likes.DeleteAsync(existing, cancellationToken);
        }

        return true;
    }

    public async Task<AdminPostLikeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var like = await likes.GetByIdAsync(id, cancellationToken);
        return like is null ? null : ToDto(like);
    }

    public async Task<bool> UpdateAsync(int id, int postId, string userId, CancellationToken cancellationToken = default)
    {
        var like = await likes.GetByIdAsync(id, cancellationToken);
        if (like is null || await posts.GetByIdAsync(postId, cancellationToken) is null
            || await users.GetByIdAsync(userId, cancellationToken) is null
            || await likes.ExistsAsync(postId, userId, id, cancellationToken))
        {
            return false;
        }

        like.UpdateTarget(postId, userId);
        await likes.UpdateAsync(like, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var like = await likes.GetByIdAsync(id, cancellationToken);
        if (like is null)
        {
            return false;
        }

        await likes.DeleteAsync(like, cancellationToken);
        return true;
    }

    private static AdminPostLikeDto ToDto(SocialniSit.Domain.Entities.PostLike like) =>
        new(like.Id, like.PostId, like.UserId, like.CreatedAtUtc);
}
