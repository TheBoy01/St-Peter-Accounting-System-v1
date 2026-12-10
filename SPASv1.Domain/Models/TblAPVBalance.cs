using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblAPVBalance
    {
        public string APVNo { get; set; }

        public decimal APVBalance { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
