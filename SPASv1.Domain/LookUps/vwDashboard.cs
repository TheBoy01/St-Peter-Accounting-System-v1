using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class vwDashboard
    {
        public string ReferenceNo { get; set; }
        public string ReferenceType { get; set; }
        public decimal Amount { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public DateTime AuditDate { get; set; }
    }
}
