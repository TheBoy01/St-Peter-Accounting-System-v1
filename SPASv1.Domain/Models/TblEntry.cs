using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblEntry
    {
        public TblEntry()
        {
            Reference = string.Empty;
            EntryID = string.Empty;
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            BranchCode = string.Empty;
            RegionCode = string.Empty;
            TerritoryCode = string.Empty;
            Debit = 0.00M;
            Credit = 0.00M;
            Note = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(50)]
        public string Reference { get; set; }

        [StringLength(50)]
        public string EntryID { get; set; }

        [StringLength(50)]
        public string AccountCode { get; set; }

        [StringLength(200)]
        public string AccountDesc { get; set; }

        [StringLength(50)]
        public string BranchCode { get; set; }

        [StringLength(50)]
        public string RegionCode { get; set; }

        [StringLength(50)]
        public string TerritoryCode { get; set; }

        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

        public string Note { get; set; }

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
