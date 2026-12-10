using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentPrinting
    {

        public string FormOfPayment { get; set; }
        public DateTime PaymentDate { get; set; }
        public string BatchNo_From { get; set; }
        public string BatchNo_To { get; set; }
    }
}
