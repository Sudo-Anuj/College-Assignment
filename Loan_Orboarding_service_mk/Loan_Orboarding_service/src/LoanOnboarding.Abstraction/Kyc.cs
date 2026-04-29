using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace LoanOnboarding.Abstraction
{
    public class Kyc
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("userid")]
        public string UserId { get; set; }

        public string Name { get; set; }
        public string PanNumber { get; set; }
        public string AadharNumber { get; set; }
        public string Email { get; set; }
        public bool IsVerified { get; set; }
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string OTP { get; set; }
    }
}