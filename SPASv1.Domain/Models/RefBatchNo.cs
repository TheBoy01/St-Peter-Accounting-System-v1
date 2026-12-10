using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefBatchNo
    {
        public int BatchNo { get; set; }

        public string SourceDoc { get; set; }

        public int ReportYear { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }

}
