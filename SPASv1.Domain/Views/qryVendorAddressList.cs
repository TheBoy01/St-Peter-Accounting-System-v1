using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryVendorAddressList
    {

        public string VendorID { get; set; }
        public string AddressType { get; set; }
        public string AddressNo { get; set; }
        public string Street { get; set; }
        public string Barangay { get; set; }
        public string District { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string ZipCode { get; set; }
        public string IsDefault { get; set; }
        public string IsActive { get; set; }

    }
}
