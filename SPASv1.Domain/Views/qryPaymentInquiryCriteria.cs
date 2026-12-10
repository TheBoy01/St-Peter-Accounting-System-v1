using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentInquiryCriteria
    { 

        public string TypeOfPayment { get; set; }

        public string PaymentStatus { get; set; }
         
        public string PaymentNo { get; set; }

        public string APVNo { get; set; }

        public string PayeeFN { get; set; }

        public string PayeeLN { get; set; }

        public string CheckNo { get; set; }

        public string Remarks { get; set; }

    }
}
