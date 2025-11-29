using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankApplication.Model
{
    public class Login
    {
        [Key]
        public string Username { get; set; }
        public string Password { get; set; }

    }
}
