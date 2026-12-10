using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryCommercialLoans
    {
        public String BankName { get; set; }
        public String BranchCode { get; set; }
        public String Address { get; set; }
        public String TIN { get; set; }
        public String ATC { get; set; }
        public Decimal GrossAmt { get; set; }
        public Decimal TaxAmt { get; set; }
        public Int32 Quarter { get; set; }
        public Decimal First { get; set; }
        public Decimal Second { get; set; }
        public Decimal Third { get; set; }
    }
}
