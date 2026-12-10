using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class PaymentMaintenanceParams
    {
        public qryAdvisePaymentList qryAdvisePaymentList { get; set; }

        public bool HasNoBranchEmail { get; set; }

        public bool HasNoRegisteredContact { get; set; }

        public bool IsBranchEmpty { get; set; }

        public string CurrentPaymentNo { get; set; }

        public bool IsAcctNoEmpty { get; set; }

    }
}
