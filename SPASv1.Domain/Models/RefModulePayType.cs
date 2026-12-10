using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefModulePayType
    {

        public int RequestType { get; set; }

        public string RequestDesc { get; set; }

        public string ModuleCode { get; set; }

        public string AuditUser { get; set; }

        public DateTime Auditdate { get; set; }

    }
}
