namespace InterestMatch.Api.Options;

public sealed class MongoOptions
{
    public const string SectionName = "Mongo";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "interestmatch_chat";
    public string MessagesCollectionName { get; set; } = "messages";
}
