using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class vw_ProdCollection
    {
        public int ReferenceNo { get; set; }
        public string IntegrationID { get; set; }
        public string BatchID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Description { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CheckBookID { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string AuditUser { get; set; }
        public DateTime AuditDate { get; set; }
    }
}
