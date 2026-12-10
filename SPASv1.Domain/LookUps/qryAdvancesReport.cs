using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryAdvancesReport
    {
        public string EmpID { get; set; }
        public string EmpName { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Particulars { get; set; }
        public string Type { get; set; }
        public string RefNo { get; set; }
        public string SeqNo { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
    }
}
