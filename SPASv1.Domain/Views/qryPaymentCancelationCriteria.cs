using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentCancelationCriteria
    {
        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string TypeOfPayment { get; set; }
    }
}
