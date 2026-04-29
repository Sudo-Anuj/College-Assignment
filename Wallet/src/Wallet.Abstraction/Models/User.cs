using System;
using Wallet.Abstraction.Interfaces;

namespace Wallet.Abstraction.Models
{
    public class User : IUser
    {
        public string Username { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;
        public string EmailAddress { get; set; }

        public int Age { get; set; }

        public string MobileNumber { get; set; }
        public string FullName { get; set; }
        public string walletId { get; set; }

        public string? PlaidAccessToken { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
