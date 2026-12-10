using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryTotalInvoiceDebitCredit
    {
        public qryTotalInvoiceDebitCredit()
        {
            TotalDebit = 0.00M;
            TotalCredit = 0.00M;
        }

        public decimal TotalDebit { get; set; }

        public decimal TotalCredit { get; set; }
        
    }
}
