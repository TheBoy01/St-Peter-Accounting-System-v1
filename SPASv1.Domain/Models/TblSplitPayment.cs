using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblSplitPayment
    {
        public int Idx { get; set; }

        public string APVNo { get; set; }

        public decimal Amount { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; } 

    }
}
