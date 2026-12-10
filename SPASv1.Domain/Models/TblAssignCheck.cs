using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblAssignCheck
    {
        public string ControlNo { get; set; }

        public string DocStart { get; set; }

        public string DocEnd { get; set; }

        public int Qty { get; set; }

        public int RemainingQty { get; set; }

        public string TypeOfPayment { get; set; }

        public string BankAcctNo { get; set; }

        public string BankCode { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
