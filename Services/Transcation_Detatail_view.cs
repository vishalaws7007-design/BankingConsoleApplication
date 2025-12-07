using BankApplication.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Services
{
    internal class Transcation_Detatail_view
    {
        public bool Transcation_Details(string user,string Amount,string ReciverUser,string CurrentBalance,string PaymentMode )
        {
            try
            {  var db =new AppDbContext();
              
                var obj = new Transaction
                {
                    TransactionId = Guid.NewGuid().ToString(),
                    SenderUserName = user,
                    SendBalance = Convert.ToDecimal(Amount),
                    ReceiverUserName = ReciverUser,
                    CurrentBalance = Convert.ToDecimal(CurrentBalance),
                    PaymentMode = PaymentMode

                };
               db.transactions.Add(obj);
               db.SaveChanges();
            }
            catch(Exception ex) { 

                Console.WriteLine(ex.ToString());
            return false;
            }

            return true;
        }
    }
}
