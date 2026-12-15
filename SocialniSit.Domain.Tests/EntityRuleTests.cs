using SocialniSit.Domain.Entities;

namespace SocialniSit.Domain.Tests;

public sealed class EntityRuleTests
{
    [Fact]
    public void Post_TrimsContentAndRetainsOwnerId()
    {
        var post = new Post("user-1", "  hello world  ");

        Assert.Equal("hello world", post.Content);
        Assert.Equal("user-1", post.UserId);
    }

    [Fact]
    public void Follow_RejectsSelfFollow()
    {
        Assert.Throws<ArgumentException>(() => new Follow("user-1", "user-1"));
    }

    [Fact]
    public void UserProfile_UpdateTrimsDisplayNameAndOptionalFields()
    {
        var profile = new UserProfile("user-1", "Initial");

        profile.Update("  New Name  ", "  Bio  ", "  Prague  ");

        Assert.Equal("New Name", profile.DisplayName);
        Assert.Equal("Bio", profile.Bio);
        Assert.Equal("Prague", profile.City);
    }

    [Fact]
    public void Comment_RejectsContentLongerThanLimit()
    {
        var longContent = new string('a', 1001);

        Assert.Throws<ArgumentException>(() => new Comment(1, "user-1", longContent));
    }

    [Fact]
    public void Comment_UpdateContentTrimsAndValidatesText()
    {
        var comment = new Comment(1, "user-1", "Original");

        comment.UpdateContent("  Updated  ");

        Assert.Equal("Updated", comment.Content);
        Assert.Throws<ArgumentException>(() => comment.UpdateContent(" "));
    }

    [Fact]
    public void PostLike_UpdateTargetChangesPostAndUser()
    {
        var like = new PostLike(1, "user-1");

        like.UpdateTarget(2, "user-2");

        Assert.Equal(2, like.PostId);
        Assert.Equal("user-2", like.UserId);
    }
}
