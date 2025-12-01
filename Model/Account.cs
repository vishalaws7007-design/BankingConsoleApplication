using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankApplication.Model
{
    internal class Account
    {
        [Key]
        public string username { get; set; }
        public int account {  get; set; }
        public int balance { get; set; }

    }
}
