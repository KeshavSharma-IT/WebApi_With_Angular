using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace CitiesManager.Core.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage ="Person Name can't be Blank")]
        public string PersonName { get; set; }

        [Required(ErrorMessage="Email can't be blank")]
        [EmailAddress(ErrorMessage ="Email should be Proper Formate")]
        [Remote(action:"IsEmailAlreadyRegister",controller:"Account", ErrorMessage= "Email is already registered")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Phone Number can't be blank")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "phone Number should contains digit only")]
        public string? PhoneNumber { get; set; }
           

        [Required(ErrorMessage ="Password can't be blank")]
        public string Password { get; set; }

        [Required(ErrorMessage ="Confirm Password can't be blank")]
        [Compare("Password", ErrorMessage ="Password and Confirm Password do not match")]
        public string? ConfirmPassword { get; set; }
    }
}
