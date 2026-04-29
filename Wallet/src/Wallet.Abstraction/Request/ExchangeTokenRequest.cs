using System;
namespace Wallet.Abstraction.Request
{
    public class ExchangeTokenRequest
    {
        public string PublicToken { get; set; }
        public string UserId { get; set; }
    }
}
