using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryVendorTaxList
    {
        [DisplayName("Vendor ID")]
        public string VendorID { get; set; }

        [DisplayName("Account Code")]
        public string AccountCode { get; set; }

        [DisplayName("Account Description")]
        public string AccountDesc { get; set; }

        //public string ATCType { get; set; }

        //public string IsDefaultATC { get; set; }

        //public string IsSubjToVAT { get; set; }
        [DisplayName("Tax Rate")]
        public decimal Credit { get; set; }
    }
}
