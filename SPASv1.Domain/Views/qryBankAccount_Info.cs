using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryBankinfo
    {
        public qryBankinfo()
        {
            BankCode = string.Empty;
            BankAccountNo = string.Empty;
            AccountType = string.Empty;
            BankName = string.Empty;
        }

        [Required]
        [StringLength(10)]
        public string BankCode  { get; set; }

        [Required]
        [StringLength(15)]
        public string BankAccountNo  { get; set; }

        [Required]
        [StringLength(10)]
        public string AccountType { get; set; }


        [Required]
        [StringLength(75)]
        public string BankName { get; set; }

    }
}
