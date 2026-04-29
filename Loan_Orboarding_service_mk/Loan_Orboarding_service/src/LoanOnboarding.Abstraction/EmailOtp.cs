using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace LoanOnboarding.Abstraction{
public class EmailOtp
{


      [BsonId] 
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;
    public string userId{get;set;}
    public string email{get;set;}
    public string Otp{get;set;}
    public DateTime ExpiryTime{get;set;}
}
}