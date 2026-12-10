using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class rptVendorBankAcctList
    {

        public string VendorID { get; set; }
        public string BankCode { get; set; }
        public string AccountType { get; set; }
        public string AccountNo { get; set; }
        public string IsDefault { get; set; }
        public string IsActive { get; set; }

    }
}
