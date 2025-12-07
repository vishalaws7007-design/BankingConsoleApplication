using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Model
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            // Replace with your SQL Server connection string
            optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS01;Database=LearningDB;Trusted_Connection=true;TrustServerCertificate=True;");
        }
        public DbSet<Login> Logins { get; set; }
        public DbSet<Signup> Signups { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction>transactions { get; set; }
        public DbSet<Loans>Loans { get; set; }

    }
}
