using System.ComponentModel.DataAnnotations;
namespace Wallet.Abstraction.Request
{
    public class DebitWalletRequest
    {
        [Required]
        public string WalletId { get; set; } = string.Empty;

        [Required]
        public string PIN { get; set; } = string.Empty;

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }
    }
}
