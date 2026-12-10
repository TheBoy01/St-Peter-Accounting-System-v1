using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryCollChecker
    {
        public string BranchCode { get; set; }
        public int TrxWeek { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Diff { get; set; }
    }
}
