using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefGroupAccount
    {
        public string GrpCode { get; set; }
        public string GrpDesc { get; set; }
        public string GrpType { get; set; }
        public bool Active { get; set; }
        public string AuditUser { get; set; }
        public DateTime AuditDate { get; set; }
        public string EditUser { get; set; }
        public DateTime EditDate { get; set; }
    }
}
