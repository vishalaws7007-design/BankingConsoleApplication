using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankApplication.Model
{
    internal class Signup
    {
        public string Name { get; set; }
        public string Password { get; set; }
       
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        [Key]
        public string username { get; set; }
    }
}
