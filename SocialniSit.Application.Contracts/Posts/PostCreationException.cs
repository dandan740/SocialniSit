namespace SocialniSit.Contracts.Posts;

public sealed class PostCreationException(Exception innerException)
    : Exception("Příspěvek se nepodařilo uložit.", innerException);
