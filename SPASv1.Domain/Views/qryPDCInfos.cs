using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPDCInfos
    {
        public string InvoiceNo { get; set; }
        public int MonthsToPay { get; set; }
        public DateTime StartCheckDate { get; set; }
        public decimal MonthlyAmount { get; set; }
        public string FormOfPayment { get; set; }
    }
}
