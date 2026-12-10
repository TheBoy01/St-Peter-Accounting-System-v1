using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblJournalVoucher
    {
        public TblJournalVoucher()
        {
            JVNo = string.Empty;
            JVDate = DateTime.Now;
            SubClass = string.Empty;
            Reference = string.Empty;
            Remarks = string.Empty;
            Status = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(50)]
        public string JVNo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime JVDate { get; set; }

        [StringLength(50)]
        public string SubClass { get; set; }

        [StringLength(50)]
        public string Reference { get; set; }

        [StringLength(250)]
        public string Remarks { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        [StringLength(50)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}