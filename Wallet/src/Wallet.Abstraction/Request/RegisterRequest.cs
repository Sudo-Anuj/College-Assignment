using System;
using System.ComponentModel.DataAnnotations;
namespace Wallet.Abstraction.Request
{
    public class CreateRequest
    {
        [Required(ErrorMessage = " Fullname is required")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = " Username is required")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(4, ErrorMessage = " Password must be atleast 4 characters ")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Email Address is required")]
        public string? EmailAddress { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(18 , 100 , ErrorMessage ="Age Must be greater than or equal to 18")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Mobile Number is required")]
        [MinLength(10, ErrorMessage = " Mobile Number must be atleast 10 digits ")]
        [MaxLength(10, ErrorMessage = " Mobile Number must be atleast 10 characters ")]
        public string MobileNumber { get; set; }
    }
}
