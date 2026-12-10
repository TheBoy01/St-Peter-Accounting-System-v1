using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblBankReconHdr
    {
        public string BankReconNo { get; set; }

        public string BankAcctNo { get; set; }

        public string BankCode { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
