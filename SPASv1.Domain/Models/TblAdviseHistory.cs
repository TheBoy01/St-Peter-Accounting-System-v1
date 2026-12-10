using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblAdviseHistory
    {
        public int Idx { get; set; }

        public string PaymentNo { get; set; }

        public string Status { get; set; }

        public string AdviseType { get; set; }

        public string NotificationType { get; set; }

        public string BodyContent { get; set; }

        public string ErrorMsg { get; set; }

        public string Recipient { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }
    }
}
