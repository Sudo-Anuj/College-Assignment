using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace Wallet.Abstraction.Request
{
    public class CreateWalletRequest
    {
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage ="Email is required")]
        public string Email { get; set; }

        [Range(18, 100 , ErrorMessage ="Age must be equal to or greater than 18")]
        public int Age { get; set; }

        [Required(ErrorMessage ="Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Mobile Number is required")]
        [MinLength(10, ErrorMessage = " Mobile Number must be atleast 10 digits ")]
        [MaxLength(10, ErrorMessage = " Mobile Number must be atleast 10 characters ")]
        public string MobileNumber { get; set; }

        [Required(ErrorMessage = " Date of birth ois required")]
        public DateTime Dob { get; set; }

        [Required]
        [MinLength(4)]
        public string PIN { get; set; }
        public string WalletId { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;


    }
}
