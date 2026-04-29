using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Verify
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    public string userid { get; set; }

    public string Email { get; set; }

    public int age { get; set; }

    public int income { get; set; }

    public int creditscore { get; set; }

    public bool isVerified { get; set; }

    public string Message { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}