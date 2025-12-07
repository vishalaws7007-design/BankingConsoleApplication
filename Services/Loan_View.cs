using BankApplication.Model;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Loan_View
    {
        public void Get_Loan(string username, int CibilScore)
        {
            if (CibilScore > 800)
            {
                var db = new AppDbContext();
                var account = db.Accounts.FirstOrDefault(x => x.username.Equals(username));
                var data = new Loans
                {
                    accountNumber = account.account.ToString(),
                    LoanAmount = "100000",
                    LoanDuration = "2Years",
                    LoanRate = "10%",
                    LoanID = Guid.NewGuid().ToString(),
                    LoanStartDate = DateTime.Now.ToString(),          // fixed
                    LoanEndDate = DateTime.Now.AddYears(2).ToString(), // fixed
                    LoanStatus = "Open",
                    LoanType = "Personal"
                };
                db.Loans.Add(data);
                account.balance = account.balance + 100000;
                db.SaveChanges();
            }
            else
            {
                Console.WriteLine("User is not applicable for Loan");
            }
        }
        public void DisplayLoaninfo(string username)
        {
            using var db = new AppDbContext();

            // Get all accounts for the user
            var accounts = db.Accounts.Where(x => x.username.Equals(username)).ToList();
            var accountNumbers = accounts.Select(a => a.account.ToString()).ToList();

            // Get loans linked to those accounts
            var loans = db.Loans.Where(l => accountNumbers.Contains(l.accountNumber)).ToList();

            if (!loans.Any())
            {
                Console.WriteLine("No loans found.");
                return;
            }

            foreach (var loan in loans)
            {
                // Parse LoanAmount and LoanRate safely
                decimal amount = 0;
                decimal rate = 0;

                decimal.TryParse(loan.LoanAmount, out amount);

                if (!string.IsNullOrEmpty(loan.LoanRate) && loan.LoanRate.EndsWith("%"))
                {
                    var rateStr = loan.LoanRate.Replace("%", "");
                    decimal.TryParse(rateStr, out rate);
                }

                // Parse duration (e.g., "2Years")
                int years = 1;
                if (!string.IsNullOrEmpty(loan.LoanDuration) && loan.LoanDuration.ToLower().Contains("years"))
                {
                    var durationStr = loan.LoanDuration.ToLower().Replace("years", "").Trim();
                    int.TryParse(durationStr, out years);
                }

                // Calculate payable amount with duration
                decimal payableAmount = amount + (amount * rate / 100 * years);

                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"LoanID       : {loan.LoanID}");
                Console.WriteLine($"Account No   : {loan.accountNumber}");
                Console.WriteLine($"Amount       : {loan.LoanAmount}");
                Console.WriteLine($"Type         : {loan.LoanType}");
                Console.WriteLine($"Duration     : {loan.LoanDuration}");
                Console.WriteLine($"Rate         : {loan.LoanRate}");
                Console.WriteLine($"Start Date   : {loan.LoanStartDate}");
                Console.WriteLine($"End Date     : {loan.LoanEndDate}");
                Console.WriteLine($"Status       : {loan.LoanStatus}");
                Console.WriteLine($"Payable Amt  : {payableAmount}");
                Console.WriteLine("--------------------------------------------------\n");
            }
        }


    }
}