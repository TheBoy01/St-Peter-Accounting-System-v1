using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace SPASv1.Domain.Models
{
    public class TblPaymentRequestDtl
    {
        public TblPaymentRequestDtl()
        {
            RequestDtlNo = string.Empty;
            RequestNo = string.Empty;
            DeptCode = string.Empty; 
            PercentCharge = 0.00M;
            ChargeAmount = 0.00M;
            Reason = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        [Key]
        [StringLength(12)]
        public string RequestDtlNo { get; set; }

        [StringLength(12)]
        public string RequestNo { get; set; }

        //[StringLength(10)]
        public string DeptCode { get; set; }
          
        [DataType(DataType.Currency)]
        public decimal PercentCharge { get; set; }

        [Required]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:N2}", ConvertEmptyStringToNull = true)]
        [DataType(DataType.Currency)]
        public decimal ChargeAmount { get; set; }

        //[StringLength(15)]
        public string Reason { get; set; }

        //[StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        //[StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
