using BankApplication.Model;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;

namespace BankApplication.Services
{
    internal class Signup_view
    {
        public bool SignUp(string username, string password, string name, string phoneNumber, string email)
        {
            bool status = false;

            try
            {
                using (var db = new AppDbContext())
                {
                    // Insert into Signups table
                    var data = new Signup
                    {
                        Email = email,
                        PhoneNumber = phoneNumber,
                        Password = password,
                        Name = name,
                        username = username   // keep property name consistent
                    };

                    db.Signups.Add(data);
                    db.SaveChanges();

                    // Call stored procedure
                    db.Database.ExecuteSqlRaw(
                        "EXEC InsertDatainLogin @Username",
                        new SqlParameter("@Username", username)
                    );
                }

                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                Console.WriteLine("Error: " + ex.Message);
            }

            return status;
        }
    }
}