using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblCheckTracking
    {

        public string TrackingNo  { get; set; }

        public string PaymentNo { get; set; }

        public DateTime CheckDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
