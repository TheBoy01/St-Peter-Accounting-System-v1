using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblPayrollDtl
    {
        public string PayrollNo { get; set; }

        public string AccountCode { get; set; }

        public string BranchAcctCodeCode { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

    }

}
