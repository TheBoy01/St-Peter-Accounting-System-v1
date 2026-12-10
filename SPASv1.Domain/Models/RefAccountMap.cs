using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefAccountMap
    {
        public RefAccountMap()
        {
            Idx = 0;
            RequestType = string.Empty;
            NormalBalance = string.Empty;
            AccountCode = string.Empty;
            SqlQuery = string.Empty;
            Hierarchy = 0;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        public int Idx { get; set; }

        [StringLength(20)]
        public string RequestType { get; set; }

        [StringLength(10)]
        public string NormalBalance { get; set; }

        [StringLength(10)]
        public string AccountCode { get; set; }

        [StringLength(150)]
        public string SqlQuery { get; set; }

        public int Hierarchy { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EndDate { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
