using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using SPASv1.Domain.Parameter;

namespace SPASv1.Domain.Models
{
    public class TblVendorATC
    {
        public TblVendorATC()
        {
            VendorID = string.Empty;
            ATCType = string.Empty;
            ATC = string.Empty;
            IsDefaultATC = false;
            IsSubjToVAT = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
            Active = false;
        }

        [Key]
        [Required]
        [StringLength(150)]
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
