using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefBankAccount
    {
        public string AccountNo { get; set; }

        public string LastUsedChequeNo { get; set; }

        public int BranchCode { get; set; }

        public string AccountType { get; set; }

        public string BankCode { get; set; }

        public string FundType { get; set; }

        public string DeptCode { get; set; }

        public string AccountCode { get; set; }

        public bool Active { get; set; }

        public string PaymentType { get; set; }

        public int BookletSize { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }
}
