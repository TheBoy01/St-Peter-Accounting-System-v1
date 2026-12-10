using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentsTransactionCriteria
    { 

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string FormOfPayment { get; set; }

        public string VendorName { get; set; }
         
    }
}
