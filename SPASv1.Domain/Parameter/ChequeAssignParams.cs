using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Parameter
{
    public class ChequeAssignParams
    {

        public bool IsCheckNoUsed { get; set; }

        public bool IsPaymentNoNotFound { get; set; }

        public string CurrentPaymentNo { get; set; }

    }
}
