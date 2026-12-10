using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblUploadedCollectionReport
    {
        [Required]
        public string PaymentNo { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        [Required]
        public string ORNo { get; set; }
         
        public DateTime DepositDateTime { get; set; }

        [Required]
        public decimal DepositAmount { get; set; }

        [Required]
        public string DepoCheckBookID { get; set; }

        [Required]
        public string CheckBookID { get; set; }

        [Required]
        public string BankAcctCode { get; set; }

        [Required]
        public string AuditUser { get; set; }

        [Required]
        public DateTime AuditDate { get; set; }
    }
}
