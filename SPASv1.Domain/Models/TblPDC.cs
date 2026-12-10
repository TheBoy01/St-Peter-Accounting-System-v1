using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblPDC
    {
        public string PaymentNumber { get; set; }

        public string InvoiceNo { get; set; }

        public decimal AmountDue { get; set; } 

        public string VendorID { get; set; }

    } 
}
