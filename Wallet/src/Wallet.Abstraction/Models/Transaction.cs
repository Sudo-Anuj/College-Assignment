using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Transactions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Wallet.Abstraction.Interfaces;
namespace Wallet.Abstraction.Models
{
    public class Transaction
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string WalletId { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //public Wallet? Wallet{get; set;}
    }
}
