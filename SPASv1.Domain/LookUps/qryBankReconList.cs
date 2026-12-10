using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryBankReconList
    { 
        public string PaymentNumber { get; set; }
        public string CheckName { get; set; }
        public string BankReconNo { get; set; }
        public string CheckNo { get; set; }
        public decimal Amount { get; set; }
        public string PostingDate { get; set; }
        public string BranchDescription { get; set; }
        public string StatusDescription { get; set; }
        public string BankStatus { get; set; }
        public string PaymentRemarks { get; set; } 
    }
}
