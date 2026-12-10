using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryChargeInfo
    {
        public qryChargeInfo()
        {
            DepartmentCode = string.Empty;
            DivisionTerritory = string.Empty;
            PercentCharge = 0.00M;
            ChargeAmount = 0.00M;
            Reason = string.Empty;
            AmountDue = 0.00M;
            ToBeInsertChargeAmount = 0.00M;
            TotalChargeAmountInGrid = 0.00M;
            TotalPercentCharge = 0.00M; 
        }

         [Required]
         [StringLength(100)]
        public string DepartmentCode { get; set; }


         [Required]
        [StringLength(100)]
        public string DivisionTerritory { get; set; }


        [Required]
        [DataType(DataType.Currency)]
        public decimal PercentCharge { get; set; }


        [Required]
        [DataType(DataType.Currency)]
        public decimal ChargeAmount { get; set; }


        //[Required]
        //[StringLength(15)]
        public string Reason { get; set; }


        [Required]
        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal ToBeInsertChargeAmount { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal TotalChargeAmountInGrid { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal TotalPercentCharge { get; set; }

    }
}
