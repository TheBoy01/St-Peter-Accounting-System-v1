using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryInvoice_TransStat
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public string InvoiceDate { get; set; }

        [DisplayName("Payee")]
        public string VendorName { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        [DisplayName("Amount Due")]
        public decimal AmountDue { get; set; }

        [DisplayName("CV No")]
        public string CVNo { get; set; }

        [DisplayName("CV Name")]
        public string CVName { get; set; }

        [DisplayName("CV Date")]
        public string CVDate { get; set; }

        [DisplayName("Check No.")]
        public string CheckNo { get; set; }

        [DisplayName("Status")]
        public string InvoiceStat { get; set; }

        [DisplayName("Reason")]
        public string Reason { get; set; }

        [DisplayName("Purpose")]
        public string Remarks { get; set; }

        [DisplayName("Invoice Type")]
        public string InvoiceType { get; set; }

        [DisplayName("ClassID")]
        public string ClassID { get; set; }

        [DisplayName("Audit UserName")]
        public string AuditUserName { get; set; }

        [DisplayName("Username")]
        public string UserName { get; set; }

        [DisplayName("Reference")]
        public string Reference { get; set; }

        public string PaymentStatus { get; set; }

        public string APVStatus { get; set; }


    }
}
