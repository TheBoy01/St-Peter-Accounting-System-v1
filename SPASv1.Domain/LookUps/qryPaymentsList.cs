using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryPaymentsList
    {

        public string BatchNo { get; set; }

        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentCheckNo { get; set; }

        public string Remarks { get; set; }

        public decimal PaymentAmount { get; set; }

        public string Payee { get; set; }

        public string TypeOfPayment { get; set; }

    }
}
