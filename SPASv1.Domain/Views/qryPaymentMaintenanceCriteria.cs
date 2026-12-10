using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentMaintenanceCriteria
    {

        public DateTime StarDate { get; set; }

        public DateTime EndDate { get; set; }

        public string PaymentNo { get; set; }

        public string FOP { get; set; }

        public string BatchNo { get; set; }
    }
}
