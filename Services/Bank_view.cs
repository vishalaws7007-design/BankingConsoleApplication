using BankApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Bank_view
    {
        public bool Bank(string User,string BankNumber,string Amount)
        {
            bool Tran_status = false;
            try
            {
                var db = new AppDbContext();
                int transferAmount = Convert.ToInt32(Amount);
                // Find sender account
                var senderAccount = db.Accounts.FirstOrDefault(x => x.username == User);
                if (senderAccount == null)
                {
                    Console.WriteLine("Sender account not found");
                    return false;
                }
                if (senderAccount.balance < transferAmount)
                {
                    Console.WriteLine("Balance is insufficient");
                    return false;
                }
           
                // Find receiver account
                var receiverAccount = db.Accounts.FirstOrDefault(x => x.account.Equals(Convert.ToInt32(BankNumber)));
                if (receiverAccount == null)
                {
                    Console.WriteLine("Receiver account not found");
                    return false;
                }
                // Perform transfer
                senderAccount.balance -= transferAmount;
                receiverAccount.balance += transferAmount;
                db.SaveChanges();
                Tran_status = true;
                if (Tran_status)
                {
                    var obj = new Transcation_Detatail_view();
                    obj.Transcation_Details(User, Amount, receiverAccount.username, senderAccount.balance.ToString(), "Bank Transfer");
                }
                Console.WriteLine("Transfer successful");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return Tran_status;
        }
    }
}

