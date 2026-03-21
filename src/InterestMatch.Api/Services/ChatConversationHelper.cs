namespace InterestMatch.Api.Services;

public static class ChatConversationHelper
{
    public static string BuildConversationId(Guid user1Id, Guid user2Id)
    {
        var ordered = new[] { user1Id.ToString("N"), user2Id.ToString("N") }
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();

        return $"{ordered[0]}_{ordered[1]}";
    }
}
