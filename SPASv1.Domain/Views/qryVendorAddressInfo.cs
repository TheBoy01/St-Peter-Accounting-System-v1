using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryVendorAddressInfo
    {
        public qryVendorAddressInfo()
        {
            AddressType = string.Empty;
            AddressNo = string.Empty;
            Street = string.Empty;
            Barangay = string.Empty;
            District = string.Empty;
            City = string.Empty;
            Province = string.Empty;
            ZIPCode = string.Empty;
        }

        //[Required]
        //[StringLength(15)]
        public string AddressType { get; set; }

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

    }
}
