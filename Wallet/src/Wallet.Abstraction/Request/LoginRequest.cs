using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
namespace Wallet.Abstraction.Request
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = null!;
    }
}
