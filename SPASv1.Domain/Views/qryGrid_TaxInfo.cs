using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryGrid_TaxInfo
    {
        public qryGrid_TaxInfo()
        {
            VendorID = string.Empty;
            ATCType = string.Empty;
            ATC = string.Empty;
            IsDefaultATC = false;
            IsSubjToVAT = false;
            Active = false;
        
        }

        [Key]
        [Required]
        [StringLength(15)]
        public string VendorID { get; set; }

        [Required]
        [StringLength(10)]
        public string ATCType { get; set; }

        [Key]
        [Required]
        [StringLength(6)]
        public string ATC { get; set; }

        [Required]
        public bool IsDefaultATC { get; set; }

        [Required]
        public bool IsSubjToVAT { get; set; }

        [Required]
        public bool Active { get; set; }

    }
}
