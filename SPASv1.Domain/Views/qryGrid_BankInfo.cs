using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryGrid_BankInfo
    {

        public qryGrid_BankInfo()
        {
            VendorBankID = string.Empty;
            VendorID = string.Empty;
            BankCode = string.Empty;
            AccountType = string.Empty;
            AccountNo = string.Empty;
            IsDefaultBank = false;
        }


        [Key]
        [Required]
        [StringLength(12)]
        public string VendorBankID { get; set; }

        [Key]
        [Required]
        [StringLength(15)]
        public string VendorID { get; set; }

        [Required]
        [StringLength(10)]
        public string BankCode { get; set; }

        [Required]
        [StringLength(10)]
        public string AccountType { get; set; }

        [Required]
        [StringLength(15)]
        public string AccountNo { get; set; }

        [Required]
        public bool IsDefaultBank { get; set; }

    }
}
