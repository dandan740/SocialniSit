using SocialniSit.Contracts.Comments;
using SocialniSit.Contracts.Posts;
using SocialniSit.Domain.Entities;

namespace SocialniSit.Application.Comments;

public sealed class CommentService(ICommentRepository comments, IPostRepository posts) : ICommentService
{
    public async Task<IReadOnlyList<AdminCommentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await comments.GetAllAsync(cancellationToken);
        return all.Select(ToDto).ToList();
    }

    public Task<IReadOnlyList<CommentListItem>> GetByPostIdsAsync(IReadOnlyList<int> postIds, CancellationToken cancellationToken = default)
    {
        return postIds.Count == 0 ? Task.FromResult<IReadOnlyList<CommentListItem>>([]) : comments.GetByPostIdsAsync(postIds, cancellationToken);
    }

    public async Task<bool> AddAsync(int postId, string userId, string content, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ArgumentException("Uživatel je povinný.", nameof(userId));
        }

        if (await posts.GetByIdAsync(postId, cancellationToken) is null)
        {
            return false;
        }

        await comments.AddAsync(new Comment(postId, userId, content), cancellationToken);
        return true;
    }

    public async Task<AdminCommentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var comment = await comments.GetByIdAsync(id, cancellationToken);
        return comment is null ? null : ToDto(comment);
    }

    public async Task<bool> UpdateAsync(int id, string content, CancellationToken cancellationToken = default)
    {
        var comment = await comments.GetByIdAsync(id, cancellationToken);
        if (comment is null)
        {
            return false;
        }

        comment.UpdateContent(content);
        await comments.UpdateAsync(comment, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var comment = await comments.GetByIdAsync(id, cancellationToken);
        if (comment is null)
        {
            return false;
        }

        await comments.DeleteAsync(comment, cancellationToken);
        return true;
    }

    private static AdminCommentDto ToDto(Comment comment) =>
        new(comment.Id, comment.PostId, comment.UserId, comment.Content, comment.CreatedAtUtc);
}
