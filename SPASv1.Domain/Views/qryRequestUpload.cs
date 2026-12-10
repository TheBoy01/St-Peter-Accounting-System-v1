using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryRequestUpload
    {
        public qryRequestUpload()
        {
            DepartmentCode = string.Empty; 
            Department = string.Empty;
            DivTer = string.Empty;
            PercentCharge = 0.00M;
            ChargeAmount = 0.00M; 
            Reason = string.Empty;
        }

        [Required]
        [StringLength(10)]
        public string DepartmentCode { get; set; }
         
        [Required]
        [StringLength(50)]
        public string Department { get; set; }

        [Required]
        [StringLength(150)]
        public string DivTer { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal PercentCharge { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal ChargeAmount { get; set; }

        [StringLength(15)]
        public string Reason { get; set; }




    }
}
