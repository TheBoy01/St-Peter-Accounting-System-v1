using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryTrialBalance
    {
        public string AccountCode { get; set; }
        public string AccountName { get; set; }
        public string Type { get; set; }
        public string NormalBalance { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
