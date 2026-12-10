using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblCSPHdr
    {

        public string BillingBatchName { get; set; }

        [DisplayName("Billing No")]
        public string BillingNo { get; set; }

        [DisplayName("Vendor ID")]
        public string VendorID { get; set; }

        [DisplayName("Disbursement Amount")]
        public decimal DisbursementAmount { get; set; }

        public decimal WreathAmount { get; set; }

        [DisplayName("Amount Due")]
        public decimal AmountDue { get; set; }

        public string Remarks { get; set; }


        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
