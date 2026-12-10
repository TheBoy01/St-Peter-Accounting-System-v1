using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class vw_Production
    {
        public int ReferenceNo { get; set; }
        public string IntegrationID { get; set; }
        public string BatchID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string DocType { get; set; }
        public string ProdType { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Description { get; set; }
        public DateTime TaxSched { get; set; }
        public decimal OnAccount { get; set; }
        public decimal Sales { get; set; }
        public decimal TradeDiscount { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public string AuditUser { get; set; }
        public DateTime AuditDate { get; set; }
    }
}
