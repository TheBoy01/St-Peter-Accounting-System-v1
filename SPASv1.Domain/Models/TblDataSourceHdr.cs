using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblDataSourceHdr
    {
        public string BatchName { get; set; }

        public string ReferenceNo { get; set; }

        public string ClassID { get; set; }

        public string VendorID { get; set; }

        public string BankCode { get; set; }

        public string BankAccountNumber { get; set; }

        public string CompanyName { get; set; }

        public string CheckName { get; set; }

        public string AccountDeptCode { get; set; }

        public string Reason { get; set; }

        public string Remarks { get; set; }

        public decimal AmountDue { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal DebitInput { get; set; }

        public decimal CreditWtax { get; set; }

        public decimal CreditMisc { get; set; }

        public decimal CreditAP { get; set; }

        public string Email { get; set; }

        public string ContactNo { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; } 
    }
}
