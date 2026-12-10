using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class rptAPVStatExcel
    {

        public string InvoiceNo { get; set; }

        public string Reference { get; set; }

        public string InvoiceDate { get; set; }

        public string CVNo { get; set; }

        public string CVDate { get; set; }

        public string InvoiceType { get; set; }

        public string ClassID { get; set; }

        public string InvoiceStat { get; set; }

        public string VendorName { get; set; }

        public decimal AmountDue { get; set; }
       // public decimal GrossAmount { get; set; }

        public string UserName { get; set; }

        public string Remarks { get; set; }

        public string CheckName { get; set; }

        public string Reason { get; set; }

        public string BankDetails { get; set; }

    }
}
