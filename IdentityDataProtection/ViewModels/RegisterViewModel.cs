using System;
using System.ComponentModel.DataAnnotations;

namespace IdentityDataProtection.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Email { get; set; }
        [Required]

        public String Password { get; set; }
    }
}

