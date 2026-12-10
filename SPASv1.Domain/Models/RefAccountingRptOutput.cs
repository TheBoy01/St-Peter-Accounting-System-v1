using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefAccountingRptOutput
    {
        public string OutputName { get; set; }

        public int Hierarchy { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }
    }
}
