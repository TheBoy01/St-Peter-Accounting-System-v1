using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblDefaultEntry
    {
        public TblDefaultEntry()
        {
            DfltCode = string.Empty;
            CMDMType = string.Empty;
            DfltDesc = string.Empty;
            AccCode = string.Empty;
            AccDesc = string.Empty;
            DCMarker = string.Empty;
            AuditDate = DateTime.Now;
            AuditUser = string.Empty;
            EditDate = DateTime.Now;
            EditUser = string.Empty;
        }

        [StringLength(50)]
        public string DfltCode { get; set; }

        [StringLength(50)]
        public string CMDMType { get; set; }

        [StringLength(50)]
        public string DfltDesc { get; set; }

        [StringLength(50)]
        public string AccCode { get; set; }

        [StringLength(50)]
        public string AccDesc { get; set; }

        [StringLength(50)]
        public string DCMarker { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

        [StringLength(50)]
        public string EditUser { get; set; }

    }
}
