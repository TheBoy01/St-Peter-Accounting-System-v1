using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryVendorAddress
    {
        public string AddressID { get; set; }

        public string AddressType { get; set; }

        public bool IsDefaultAddress { get; set; }

        public string AddressNo { get; set; }

        public string Street { get; set; }

        public string Barangay { get; set; }

        public string District { get; set; }

        public string City { get; set; }

        public string Province { get; set; }

        public string ZIPCode { get; set; }

    }
}
