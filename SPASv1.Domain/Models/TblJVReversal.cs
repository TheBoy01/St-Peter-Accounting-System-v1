using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblJVReversal
    {
        public TblJVReversal()
        {
            JVNo = string.Empty;
            Schedule = DateTime.Now;
            ReverseID = string.Empty;
            AuditDate = DateTime.Now;
            AuditUser = string.Empty;
        }

        [StringLength(50)]
        public string JVNo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Schedule { get; set; }

        [StringLength(50)]
        public string ReverseID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string AuditUser { get; set; }

    }
}

