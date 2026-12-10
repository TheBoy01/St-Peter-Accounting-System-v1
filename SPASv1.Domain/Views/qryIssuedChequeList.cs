using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryIssuedChequeList
    {

        public string ReferenceNo { get; set; }

        public string AccountNumber { get; set; }

        public string CheckNo { get; set; }

        public DateTime CheckDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public string Payee { get; set; }

        public string NotYet { get; set; }

        public string ORNumber { get; set; }

        public string CheckStat { get; set; }

        public string Stat { get; set; }

        public string WorkFlowStat { get; set; }

        public string TypeOfPayment { get; set; }
    }
}
