using BankApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Transaction_View
    {
        public bool transaction(String User)
        {
            var db = new AppDbContext();
            var data = db.transactions
                         .Where(x => x.SenderUserName.Equals(User))
                         .ToList();
            Console.WriteLine("***********Transaction History*************");
            foreach (var transaction in data)
            {
               
                Console.WriteLine(
                    "\nSender Name: " + transaction.SenderUserName + " | " +
                    "Receiver Name: " + transaction.ReceiverUserName + " | " +
                    "Transaction Amount: " + transaction.SendBalance + " | " +
                    "Current Balance: " + transaction.CurrentBalance + " | " +
                    "Transaction ID: " + transaction.TransactionId + " | " +
                    "Payment Mode: " + transaction.PaymentMode
                );
            }
            return true;
        }
    }
}
