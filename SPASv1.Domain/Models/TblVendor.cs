using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblVendor
    {
        public TblVendor()
        {
            VendorID = string.Empty;
            VendorType = string.Empty;
            CompanyName = string.Empty;
            LastName = string.Empty;
            FirstName = string.Empty;
            MiddleName = string.Empty;
            DisplayName = string.Empty;
            RefNo = string.Empty;
            TIN = string.Empty;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now; 
        }

        [Key]
        [Required]
        [StringLength(150)]
        public string VendorID { get; set; }

        //[Required]
        [StringLength(15)]
        public string VendorType { get; set; }

        //[Required]
        [StringLength(150)]
        public string CompanyName { get; set; }

        //[Required]
        [StringLength(150)]
        public string LastName { get; set; }

        //[Required]
        [StringLength(150)]
        public string FirstName { get; set; }

        //[Required]
        [StringLength(150)]
        public string MiddleName { get; set; }

        [StringLength(350)]
        public string DisplayName { get; set; }

        //[Required]
        [StringLength(150)]
        public string RefNo { get; set; }

        //[Required]
        [StringLength(20)]
        public string TIN { get; set; }

        [Required]
        public bool Active { get; set; }

        [Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        //[Required]
        public bool UploadStat { get; set; }

        [Required]
        [StringLength(25)]
        public string EditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }

}
