using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblPrintedPayment
    {
        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public string CheckName { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
