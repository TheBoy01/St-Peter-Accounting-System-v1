using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryCSPCollection
    {

        public string CompanyCode { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal CSPAmount { get; set; }

        public string BillingNo { get; set; }

        public string PaymentNo { get; set; }

    }
}
