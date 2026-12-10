using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblHistory
    {
        public TblHistory()
        {
            HistoryID = string.Empty;
            ReferenceNo = string.Empty;
            ReferenceType = string.Empty;
            Status = string.Empty;
            Sort = 0;
            AuditDate = DateTime.Now;
            AuditUser = string.Empty;
        }

        [StringLength(50)]
        public string HistoryID { get; set; }

        [StringLength(50)]
        public string ReferenceNo { get; set; }

        [StringLength(50)]
        public string ReferenceType { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        public int Sort { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string AuditUser { get; set; }
    }
}
