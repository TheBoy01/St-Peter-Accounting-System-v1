using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qry2307rpt
    {

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string InvoiceDateFrom { get; set; }

        public string InvoiceDateTo { get; set; }

        public string TIN { get; set; }

        public string Payee { get; set; }

        public string Remarks { get; set; }
         
        public decimal AmountDue { get; set; }

        public string TypeOfPayment { get; set; }

        public string Status { get; set; }

        public string Address { get; set; }

        public string ZipCode { get; set; }

        public int ClassID { get; set; }

        public string ATCDesc { get; set; }

        public string ATC { get; set; }

        public decimal ? Tax { get; set; }

        public decimal Total { get; set; }

        public decimal ? FirstMonth { get; set; }

        public decimal ? SecondMonth { get; set; }

        public decimal ? ThirdMonth { get; set; }
          
    }
}
