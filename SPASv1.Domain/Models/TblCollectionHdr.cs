using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblCollectionHdr
    {
        public TblCollectionHdr()
        {
            RefNo = string.Empty;
            Filename = string.Empty;
            TrxDate = DateTime.Now;
            TrxMonth = string.Empty;
            TrxWeek = 0;
            Status = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(25)]
        public string RefNo { get; set; }

        [StringLength(250)]
        public string Filename { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime TrxDate { get; set; }

        [StringLength(50)]
        public string TrxMonth { get; set; }

        public int TrxWeek { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
