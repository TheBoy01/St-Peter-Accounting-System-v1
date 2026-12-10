using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblROPCheck
    { 
        public string CheckNo { get; set; }

        public decimal CheckAmount { get; set; }

        public string CheckBranch { get; set; }

        public string LPANo { get; set; }

        public DateTime DateProcessed { get; set; }

        public DateTime DateCleared { get; set; }

        public string BatchNo { get; set; }

        public string Remarks { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
