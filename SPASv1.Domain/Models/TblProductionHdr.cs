using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblProductionHdr
    {
        public TblProductionHdr()
        {
            ReferenceNo = 0;
            IntegrationID = string.Empty;
            BatchID = string.Empty;
            TransactionDate = Convert.ToDateTime("1/1/1900");
            DocType = string.Empty;
            ProdType = string.Empty;
            CustomerID = string.Empty;
            Description = string.Empty;
            TaxSched = Convert.ToDateTime("1/1/1900");
            OnAccount = 0.00M;
            Sales = 0.00M;
            TradeDiscount = 0.00M;
            Total = 0.00M;
            Status = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        public int ReferenceNo { get; set; }

        [StringLength(50)]
        public string IntegrationID { get; set; }

        [StringLength(50)]
        public string BatchID { get; set; }

        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [StringLength(50)]
        public string DocType { get; set; }

        [StringLength(50)]
        public string ProdType { get; set; }

        [StringLength(50)]
        public string CustomerID { get; set; }

        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime TaxSched { get; set; }

        [DataType(DataType.Currency)]
        public decimal OnAccount { get; set; }

        [DataType(DataType.Currency)]
        public decimal Sales { get; set; }

        [DataType(DataType.Currency)]
        public decimal TradeDiscount { get; set; }

        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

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
