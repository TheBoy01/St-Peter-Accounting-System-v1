using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryMatch
    {
        public String CMDMNo { get; set; }
        public String EmpID { get; set; }
        public Decimal Amount { get; set; }
        public Decimal Paid { get; set; }
        public Decimal Balance { get; set; }
        public String Principal { get; set; }
    }
}
