using System.ComponentModel.DataAnnotations;
namespace Wallet.Abstraction.Request
{
    public class GetBalanceRequest
    {
        [Required(ErrorMessage = "Wallet Id is required")]
        public string walletId { get; set; } = string.Empty;

        [Required(ErrorMessage = "PIN is required")]
        public string PIN { get; set; } = string.Empty;
    }
}
