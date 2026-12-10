using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryNewAssignCheck
    {

        public string DocStart { get; set; }
        public string DocEnd { get; set; }
        public int Qty { get; set; }
        public int RemainingQty { get; set; }
        public string BankAcctNo { get; set; }
        public string BankCode { get; set; }
        public string TypeOfPayment { get; set; }

    }
}
