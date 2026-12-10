using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryROPList
    {

        public string BatchName { get; set; }

        public string ReferenceNo { get; set; }

        public string VendorID { get; set; }
        public string BankCode { get; set; }
        public string BankAccountNumber { get; set; }
        public string VendorName { get; set; }
        public string CheckName { get; set; }
        public string AccountDeptCode { get; set; }
        public string Reason { get; set; }
         [DisplayName("Purpose")]
        public string Remarks { get; set; }
        public decimal AmountDue { get; set; }
        public decimal DebitAmount { get; set; }
        public decimal DebitInput { get; set; }
        public decimal CreditWtax { get; set; }
        public decimal CreditMisc { get; set; }

        [DisplayName("Endorsement Date")]
        public DateTime EndorsementDate { get; set; }

         [DisplayName("Disbursement")]
        public decimal CreditAP { get; set; }

        [DisplayName("Remarks")]
        public string Error { get; set; }

    }
}
