using BankApplication.Model;
using System;
using System.Linq;

namespace BankApplication.Services
{
    internal class GetCibilScore
    {
        public int CibilScore(string userName)
        {
            using var db = new AppDbContext();

            // Get accounts directly without ToList() unless needed
            var accounts = db.Accounts
                             .Where(a => a.username == userName)
                             .ToList();

            if (!accounts.Any())
                return 0; // No accounts found

            foreach (var account in accounts)
            {
                if (account.balance > 5000) // Balance is already numeric
                {
                    var loanDetails = db.Loans
                                        .Where(l => l.accountNumber == account.account.ToString())
                                        .ToList();

                    // Example: adjust score based on loan details
                    if (loanDetails.Any())
                    {

                        return 750; // placeholder score
                    }
                    else {

                        return 850;
                    }
                }
            }

            return 600; // default score if no qualifying loans
        }
    }
}