using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblCollectionDtl
    {
        public TblCollectionDtl()
        {
            Reference = string.Empty;
            DetailID = string.Empty;
            TrxDate = DateTime.Now;
            Remarks = string.Empty;
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            BranchCode = string.Empty;
            DivisionCode = string.Empty;
            TerritoryCode = string.Empty;
            Debit = 0.00M;
            Credit = 0.00M;
            Note = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
        }

        [StringLength(25)]
        public string Reference { get; set; }

        [StringLength(50)]
        public string DetailID { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime TrxDate { get; set; }

        [StringLength(250)]
        public string Remarks { get; set; }

        [StringLength(15)]
        public string AccountCode { get; set; }

        [StringLength(100)]
        public string AccountDesc { get; set; }

        [StringLength(6)]
        public string BranchCode { get; set; }

        [StringLength(15)]
        public string DivisionCode { get; set; }

        [StringLength(15)]
        public string TerritoryCode { get; set; }

        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

        public string Note { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

    }
}
