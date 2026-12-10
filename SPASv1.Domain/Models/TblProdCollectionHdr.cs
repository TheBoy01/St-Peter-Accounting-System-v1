using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblProdCollectionHdr
    {
        public TblProdCollectionHdr()
        {
            ReferenceNo = 0;
            IntegrationID = string.Empty;
            BatchID = string.Empty;
            TransactionDate = Convert.ToDateTime("1/1/1900");
            Description = string.Empty;
            CustomerID = string.Empty;
            CheckBookID = string.Empty;
            Amount = 0.00M;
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

        public string Description { get; set; }

        [StringLength(50)]
        public string CustomerID { get; set; }

        [StringLength(50)]
        public string CheckBookID { get; set; }

        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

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
