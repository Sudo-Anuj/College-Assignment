using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Transactions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Wallet.Abstraction.Interfaces;

namespace Wallet.Abstraction.Models
{
    public class Wallet : IWallet
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        [BsonElement("WalletId")]
        public string WalletId { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        public int Age { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string MobileNumber { get; set; }

        public DateTime Dob { get; set; }

        [Required]
        public string PIN { get; set; }

        public decimal Balance { get; set; } = 0;

        // Important: link wallet to user
        public string Username { get; set; } = string.Empty;

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
