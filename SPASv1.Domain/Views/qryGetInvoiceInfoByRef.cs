using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryGetInvoiceInfoByRef
    {
        public string InvoiceNo { get; set; }
        public string InvoiceType { get; set; }
        public int RequestType { get; set; }
        public string VendorID { get; set; }
        public string VendorName { get; set; }
        public decimal AmountDue { get; set; }
        public string CheckName { get; set; }
        public string DeptCode { get; set; }
        public string Purpose { get; set; }
        public string Reason { get; set; }
    }
}
