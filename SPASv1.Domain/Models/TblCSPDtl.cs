using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblCSPDtl
    {
        public int Idx { get; set; }

        public string BillingNo { get; set; }

        public string AccountCode { get; set; }

        public string BranchAcctCode { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

    }
}
