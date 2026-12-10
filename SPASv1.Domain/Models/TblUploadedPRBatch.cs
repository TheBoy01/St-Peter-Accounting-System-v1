using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblUploadedPRBatch
    {
        public string PR_Batch_FileName { get; set; }

        public string PR_Batch_RequestNo { get; set; }

        public decimal PR_TotalAmount { get; set; }

        public bool UploadStat { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
