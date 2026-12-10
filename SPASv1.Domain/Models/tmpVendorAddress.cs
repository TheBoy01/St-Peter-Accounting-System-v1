using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
   public class tmpVendorAddress
    {
        public string AddressID { get; set; }

        public string VendorID { get; set; }

        public string AddressType { get; set; }

        public bool IsDefaultAddress { get; set; }

        public string AddressNo { get; set; }

        public string Street { get; set; }

        public string Barangay { get; set; }

        public string District { get; set; }

        public string City { get; set; }

        public byte Province { get; set; }

        public char ZIPCode { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }
}
