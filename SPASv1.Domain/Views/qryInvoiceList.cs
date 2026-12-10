using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPostingInvoiceList
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }   

        [DisplayName("Reference No")]
        public string ReferenceNo { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; } 

        [DisplayName("Disbursement Amount")]
        public decimal Disbursement { get; set; }

        [DisplayName("Form of Payment")]
        public string FormOfPayment { get; set; }

        [DisplayName("APV Type")]
        public string InvoiceType { get; set; }

        [DisplayName("Class ID")]
        public string ClassID { get; set; }

        [DisplayName("Audit User")]
        public string AuditUser { get; set; } 

    }
}
