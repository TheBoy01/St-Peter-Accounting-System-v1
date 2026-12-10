using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblJournalVoucherDtl
    {
        public TblJournalVoucherDtl()
        {
            JVNo = string.Empty;
            JVDTLID = string.Empty;
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            Branch = string.Empty;
            Territory = string.Empty;
            Debit = 0.00M;
            Credit = 0.00M;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(50)]
        public string JVNo { get; set; }

        [StringLength(50)]
        public string JVDTLID { get; set; }

        [StringLength(50)]
        public string AccountCode { get; set; }

        [StringLength(50)]
        public string AccountDesc { get; set; }

        [StringLength(50)]
        public string Branch { get; set; }

        [StringLength(50)]
        public string Territory { get; set; }

        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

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
