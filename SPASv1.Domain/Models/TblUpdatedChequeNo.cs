using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblUpdatedChequeNo
    {
        public string PaymentNumber { get; set; }

        public string OldCheckNo { get; set; }

        public string NewCheckNo { get; set; }

        public DateTime AuditDate { get; set; }

        public string AuditUser { get; set; }

    } 
}
