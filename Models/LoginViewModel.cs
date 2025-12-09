using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication1.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="vui lòng nhập email")]
        [EmailAddress(ErrorMessage ="email không hợp lệ")]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}