using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryInvoiceLookUp
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        public string ReferenceNo { get; set; }

        public string Status { get; set; }

        public string VendorID { get; set; }    

        public decimal AmountDue { get; set; }

        public string Remarks { get; set; }

        public string Username { get; set; }

        public string ClassID { get; set; }

        public string PaymentStatus { get; set; }

    }
}
