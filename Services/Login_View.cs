using BankApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Login_View
    {
        public bool Login(string Name, string password)
        {
            bool login_status = false;
            using var db = new AppDbContext();
            var userdetails = db.Logins
          .FirstOrDefault(x => x.Username == Name && x.Password == password);

            if (userdetails != null)
            {
                Console.WriteLine("Login Successful! Welcome " + userdetails.Username);
                Console.ReadLine();
                login_status = true;
            }
            else
            {
                Console.WriteLine("Invalid Username or Password.");
                Console.ReadLine();
                login_status = false;
            }
            return login_status;
        }
    }
}
