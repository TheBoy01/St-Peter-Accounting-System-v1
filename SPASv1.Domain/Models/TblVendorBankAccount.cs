using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblVendorBankAccount
    {
        public TblVendorBankAccount()
        {
            VendorBankID = string.Empty;
            VendorID = string.Empty;
            BankCode = string.Empty;
            AccountType = string.Empty;
            AccountNo = string.Empty;
            IsDefaultBank = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
            Active = false;
        }

        [Key]
        [Required]
        [StringLength(12)]
        public string VendorBankID { get; set; }

        [Key]
        [Required]
        [StringLength(150)]
        public string VendorID { get; set; }

        [Required]
        [StringLength(10)]
        public string BankCode { get; set; }

        [Required]
        [StringLength(10)]
        public string AccountType { get; set; }

        [Required]
        [StringLength(25)]
        public string AccountNo { get; set; }

        [Required]
        public bool IsDefaultBank { get; set; }

        [Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [Required]
        public bool UploadStat { get; set; }

        [Required]
        [StringLength(25)]
        public string EditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

        [Required]
        public bool Active { get; set; }
    }

}
