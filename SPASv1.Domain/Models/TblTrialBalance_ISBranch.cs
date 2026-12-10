using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblTrialBalance_ISBranch
    {
        public string TrxYear { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public string Type { get; set; }

        public string NormalBalance { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public bool UploadStat { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }

}
