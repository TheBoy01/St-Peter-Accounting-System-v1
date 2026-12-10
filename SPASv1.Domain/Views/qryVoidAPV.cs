using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryVoidAPV
    {
        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string PaymentNumber { get; set; }

        [DisplayName("Check Number")]
        public string CheckNo { get; set; }

        [DisplayName("Purpose")]
        public string Remarks { get; set; }

        public string ClassID { get; set; }

        public decimal AmountDue { get; set; }

        public decimal Disbursement { get; set; }

        public string VendorName { get; set; }

    }
}
