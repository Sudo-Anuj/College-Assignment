
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LoanOnboarding.Abstraction;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonElement("userName")]
    public string UserName { get; set; }

    [BsonElement("password")]
    public string Password { get; set; } 

    [BsonElement("age")]
    public int Age { get; set; }
}