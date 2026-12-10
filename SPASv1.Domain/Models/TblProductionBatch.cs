using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblProductionBatch
    {
        public TblProductionBatch()
        {
            BatchID = string.Empty;
            GroupType = string.Empty;
            TotalRows = 0;
            TotalSales = 0.00M;
            TotalTrade = 0.00M;
            GrandTotal = 0.00M;
            Status = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(50)]
        public string BatchID { get; set; }

        [StringLength(50)]
        public string GroupType { get; set; }

        public int TotalRows { get; set; }

        [DataType(DataType.Currency)]
        public decimal TotalSales { get; set; }

        [DataType(DataType.Currency)]
        public decimal TotalTrade { get; set; }

        [DataType(DataType.Currency)]
        public decimal GrandTotal { get; set; }

        [StringLength(10)]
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
