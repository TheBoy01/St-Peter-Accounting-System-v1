using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefCOAPayment
    {

        public int Idx { get; set; }
        public string AccountCode { get; set; }

        public string NormalBalance { get; set; }

        public string EqualAcctCode { get; set; }

        public string EqualAcctDesc { get; set; }

        public int ClassID { get; set; }

        public int Hierarchy { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
