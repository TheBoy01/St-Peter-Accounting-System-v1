using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryMISP_InvoiceList
    {
        [DisplayName("Vendor ID")]
        public string VendorID { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Invoice No")]
        public string InvoiceNo { get; set; }

        [DisplayName("Invoice Date")]
        public DateTime InvoiceDate { get; set; }

        [DisplayName("Reference No")]
        public string ReferenceNo { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        [DisplayName("Remarks")]
        public string Remarks { get; set; }

        [DisplayName("Form Of Payment")]
        public string FormOfPayment { get; set; }

        [DisplayName("Class ID")]
        public string ClassID { get; set; } //<-- Add sa SP

        [DisplayName("Disbursement")]
        public decimal Disbursement { get; set; }

        [DisplayName("Amount Due")]
        public decimal AmountDue { get; set; }

    }
}
