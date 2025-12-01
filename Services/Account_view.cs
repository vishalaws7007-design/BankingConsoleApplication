using BankApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Account_view
    {
        public bool Account_Details(string username)
        {
            var db = new AppDbContext();
            var result = from account in db.Accounts
                         join signup in db.Signups
                         on account.username equals signup.username
                         select new
                         {
                             Username = account.username,
                             AccountNumber = account.account,
                             Balance = account.balance,
                             Email = signup.Email,
                             PhoneNumber = signup.PhoneNumber
                         };
            Console.Clear();
            foreach (var acc in result)
            {
                Console.WriteLine("-----------------------------");
                Console.WriteLine("User Name: " + acc.Username);
                Console.WriteLine("User Account Number: " + acc.AccountNumber);
                Console.WriteLine("Balance: " + acc.Balance);
                Console.WriteLine("Email: " + acc.Email);
                Console.WriteLine("Phone: " + acc.PhoneNumber);
                Console.WriteLine("-----------------------------");
            }


            return true;
        }
    }
}
