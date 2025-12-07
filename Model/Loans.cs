using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankApplication.Model
{
    internal class Loans
    {
        public string? accountNumber { get; set; }
        public string? LoanAmount { get; set; }
        public string? LoanType { get; set; }
        [Key]
        public string? LoanID { get; set; }
        public  string? LoanDuration { get; set; }
        public string? LoanRate { get; set; }
        public string? LoanStartDate { get; set; }
        public string? LoanEndDate { get; set; }
        public string? LoanStatus { get; set; }


    }
}
