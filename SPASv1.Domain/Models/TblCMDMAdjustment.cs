using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblCMDMAdjustment
    {
        public TblCMDMAdjustment()
        {
            CMDMNo = string.Empty;
            CMDMType = string.Empty;
            TransactionDate = DateTime.Now;
            ReferenceNo = string.Empty;
            Remarks = string.Empty;
            AccountNo = string.Empty;
            Amount = 0.00M;
            HandlingFee = 0.00M;
            Branch = string.Empty;
            Territory = string.Empty;
            JVNo = string.Empty;
            isApproved = false;
            isPosted = false;
            AuditDate = DateTime.Now;
            AuditUser = string.Empty;
            EditDate = DateTime.Now;
            EditUser = string.Empty;
        }

        [Required]
        [StringLength(50)]
        public string CMDMNo { get; set; }

        [Required]
        [StringLength(50)]
        public string CMDMType { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(50)]
        public string ReferenceNo { get; set; }

        [StringLength(200)]
        public string Remarks { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountNo { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal HandlingFee { get; set; }

        [Required]
        [StringLength(50)]
        public string Branch { get; set; }

        [Required]
        [StringLength(50)]
        public string Territory { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string JVNo { get; set; }

        public bool isApproved { get; set; }

        public bool isPosted { get; set; }

        [Required]
        [StringLength(50)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

        [Required]
        [StringLength(50)]
        public string EditUser { get; set; }

    }
}
