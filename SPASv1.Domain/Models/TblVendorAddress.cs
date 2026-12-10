using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblVendorAddress
    {
        public TblVendorAddress()
        {
            AddressID = string.Empty;
            VendorID = string.Empty;
            AddressType = string.Empty;
            IsDefaultAddress = false;
            AddressNo = string.Empty;
            Street = string.Empty;
            Barangay = string.Empty;
            District = string.Empty;
            City = string.Empty;
            Province = string.Empty;
            ZIPCode = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
            Active = false;
        }

        [Key]
        [Required]
        //[StringLength(12)]
        public string AddressID { get; set; }

        [Key]
        [Required]
        //[StringLength(15)]
        public string VendorID { get; set; }

        //[Required]
        //[StringLength(15)]
        public string AddressType { get; set; }

        //[Required]
        public bool IsDefaultAddress { get; set; }

        //[Required]
        //[StringLength(10)]
        public string AddressNo { get; set; }

        //[Required]
        //[StringLength(45)]
        public string Street { get; set; }

        //[Required]
        //[StringLength(100)]
        public string Barangay { get; set; }

        //[Required]
        //[StringLength(25)]
        public string District { get; set; }

        //[Required]
        //[StringLength(25)]
        public string City { get; set; }

        //[Required]
        //[StringLength(45)]
        public string Province { get; set; }

        //[Required]
        //[StringLength(5)]
        public string ZIPCode { get; set; }

        [Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? AuditDate { get; set; }

        public bool? UploadStat { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? EditDate { get; set; }

        [Required]
        public bool Active { get; set; }

    }

}
