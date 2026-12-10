using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class VendorParams
    {
        public TblVendor TblVendor { get; set; }
        public bool VendorIsUnique { get; set; }
        public RefBank RefBank { get; set; }

        public IList<TblVendorAddress> iListVendorAddress { get; set; }
        public IList<TblVendorATC> iListVendorATC { get; set; }
        public IList<TblVendorBankAccount> iListVendorBankAccount { get; set; }

        public IList<TblVendorBankAccount> iListGridVendorBankAccount { get; set; }

        public qryBankinfo qryBankinfo { get; set; }
        public qryVendorAddressInfo qryVendorAddressInfo { get; set; }
        public qryATC qryATC { get; set; }
        public qryVendor qryVendor { get; set; }

        public IList<qryGrid_BankInfo> qryGrid_BankInfo { get; set; }

        public string VendorID { get; set; }
        public string ATC { get; set; }
        public string SelectedAccountNo { get; set; }
        public string SelectedAddressID { get; set; }
        public string SelectedVendorID { get; set; }

        public bool _BankNameIsCorrect { get; set; }
        public bool isEdit { get; set; }
        public bool IsUploaded { get; set; }

        public List<string> TotalID { get; set; }

        public bool HasMoreThanDefault { get; set; }
        public bool IsLocOutsourcedCasket { get; set; }

        public string HasInvalidChar { get; set; }

    }
}
