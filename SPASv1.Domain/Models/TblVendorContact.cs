using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblVendorContact
    {
        public string VendorID { get; set; }

        public string Vendor_EmailAddress { get; set; }

        public string Vendor_ContactNo { get; set; }

        public string Vendor_DeptCode { get; set; }

        public bool IsDefaultContact { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

        public bool Active { get; set; }

    }

}
