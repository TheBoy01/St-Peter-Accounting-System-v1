using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblAPIStatus
    {
        public string ROPReferenceNo { get; set; }

        public string RopNo { get; set; }

        public string Error { get; set; }

        public string Status { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }
    }
}
