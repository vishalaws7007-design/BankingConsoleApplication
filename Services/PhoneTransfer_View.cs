using BankApplication.Model;
using System;
using System.Linq;

namespace BankApplication.Services
{
    internal class PhoneTransfer_View
    {
        public bool PhoneTransfer(string User, string MobileNumber, string Amount)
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
                // Find receiver user by phone
                var receiverUser = db.Signups.FirstOrDefault(x => x.PhoneNumber == MobileNumber);
                if (receiverUser == null)
                {
                    Console.WriteLine("Receiver is not registered");
                    return false;
                }
                // Find receiver account
                var receiverAccount = db.Accounts.FirstOrDefault(x => x.username == receiverUser.username);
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
                    obj.Transcation_Details(User,Amount, receiverAccount.username, senderAccount.balance.ToString(),"PhoneTransfer" );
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