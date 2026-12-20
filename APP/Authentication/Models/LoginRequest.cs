using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Authentication.Models
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "{0} is required")]
        [DisplayName("User Name")]
        [StringLength(20, ErrorMessage = "{0} must be between {2} and {1} characters", MinimumLength = 3)]
        public string UserName { get; set; }

        [Required(ErrorMessage = "{0} is required")]
        [DisplayName("Password")]
        [StringLength(20, ErrorMessage = "{0} must be between {2} and {1} characters", MinimumLength = 3)]
        public string Password { get; set; }

    } 
}
