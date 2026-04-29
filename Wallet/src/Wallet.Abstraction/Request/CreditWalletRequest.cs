using System.ComponentModel.DataAnnotations;
namespace Wallet.Abstraction.Request
{
    public class CreditWalletRequest
    {
        [Required]
        public string WalletId { get; set; } = null!;
        
        [Required]
        public decimal Amount { get; set; }

    }
}
