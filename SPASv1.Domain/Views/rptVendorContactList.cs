using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class rptVendorContactList
    {

        public string VendorID { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string BranchCode { get; set; }
        public string IsDefault { get; set; }
        public string IsActive { get; set; }

    }
}
