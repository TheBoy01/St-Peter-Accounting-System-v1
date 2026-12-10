using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryChkEndorsementList
    { 
        public string PaymentNumber { get; set; }
        public string BankReconNo { get; set; }
        public string CheckNo { get; set; }
        public decimal Amount { get; set; }
        public string BranchDescription { get; set; }
        public string StatusDescription { get; set; }
        public DateTime AuditDate { get; set; }
    }
}
    