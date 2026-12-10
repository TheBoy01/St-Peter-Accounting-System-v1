using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryPostedInvoiceList
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }

        public string Payee { get; set; }

        public string VendorID { get; set; }

        public string Remarks { get; set; }

        public decimal AmountDue { get; set; }

        public decimal Balance { get; set; }

        [DisplayName("Form of Payment")]
        public string TypeOfPayment { get; set; }

        public int ClassID { get; set; }

        public string CheckName { get; set; }

        [DisplayName("Last Used Cheque No.")]
        public string LastUsedCheckNo { get; set; }
    }
}
