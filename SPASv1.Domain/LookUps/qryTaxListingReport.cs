using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryTaxListingReport
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }

        public string InvoiceDateFrom { get; set; }

        public string InvoiceDateTo { get; set; }

        public string TIN { get; set; }

        public string Payee { get; set; }

         //[DisplayName("Purpose")]
        public string Remarks { get; set; }

        public decimal AmountDue { get; set; }

        public string TypeOfPayment { get; set; }

        public string Status { get; set; }

        public string Address { get; set; }

        public string ZipCode { get; set; }

        public int ClassID { get; set; }

        public string FirstName { get; set; }

        [DisplayName("Printed")]
        public string IsPrinted { get; set; } 

    }
}
