using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace LoanOnboarding.Abstraction
{
    public class FinalStatus
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("user_id")]
        public string UserId { get; set; }

        [BsonElement("kyc_verified")]
        public bool KycVerified { get; set; }

        [BsonElement("verification_verified")]
        public bool VerificationVerified { get; set; }

        [BsonElement("final_status")]
        public bool FinalStatusValue { get; set; } // can't use FinalStatus as property name
    }
}