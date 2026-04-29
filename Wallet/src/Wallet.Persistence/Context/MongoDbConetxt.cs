using System;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Wallet.Abstraction.Models;

namespace Wallet.Persistence.Context

{
    public class MongoDbContext
    {
        public IMongoDatabase Database
        {
            get { return _database; }
        }


        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDBConnectionString"];

            // if (string.IsNullOrEmpty(connectionString))
            //     throw new Exception("CONNECTION_STRING environment variable is not set.");

            var mongoClient = new MongoClient(connectionString);

            _database = mongoClient.GetDatabase("WalletDB");
        }

        public IMongoCollection<T> GetCollection<T>(string name)
        {
            return _database.GetCollection<T>(name);
        }
        public IMongoCollection<Transaction> Transactions
    => _database.GetCollection<Transaction>("Transactions");

        public IMongoCollection<Abstraction.Models.Wallet> Wallet =>
        _database.GetCollection<Abstraction.Models.Wallet>("Wallet");
    }
}
