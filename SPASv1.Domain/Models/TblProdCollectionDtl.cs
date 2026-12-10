using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblProdCollectionDtl
    {
        public TblProdCollectionDtl()
        {
            IntegrationID = string.Empty;
            EntryID = 0;
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            DepartmentCode = string.Empty;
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
        public string IntegrationID { get; set; }

        public int EntryID { get; set; }

        [StringLength(50)]
        public string AccountCode { get; set; }

        [StringLength(250)]
        public string AccountDesc { get; set; }

        [StringLength(10)]
        public string DepartmentCode { get; set; }

        [StringLength(10)]
        public string RegionCode { get; set; }

        [StringLength(10)]
        public string TerritoryCode { get; set; }

        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

        [StringLength(250)]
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
