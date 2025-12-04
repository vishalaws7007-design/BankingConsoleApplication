using System;
using System.Collections.Generic;
using System.Text;

namespace BankApplication.Model
{
    public class Transaction
    {
        // Username of the sender
        public string SenderUserName { get; set; }

        // Username of the receiver
        public string ReceiverUserName { get; set; }

        // Amount being sent
        public decimal SendBalance { get; set; }

        // Balance after transaction
        public decimal CurrentBalance { get; set; }

        // Unique transaction identifier
        public string TransactionId { get; set; }

        // Mode of payment (e.g., UPI, Card, NetBanking)
        public string PaymentMode { get; set; }
    }
}
