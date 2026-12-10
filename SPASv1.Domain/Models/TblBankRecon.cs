using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblBankRecon
    {

        public string BankReconNo { get; set; }

        public string CheckNo { get; set; }

        public DateTime PostingDate { get; set; }

        public decimal Amount { get; set; }

        public string BankCode { get; set; }

        public string BankAcctNo { get; set; }

        public string StatusDesc { get; set; }

        public string BranchDesc { get; set; }

        public string SubscriberName { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
