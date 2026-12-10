using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.LookUps; 

namespace SPASv1.Domain.Parameter
{
    public class PLIBankMaintenanceParams
    {

        public bool IsAccountNoUsedInPostedPayment { get; set; }

        public bool IsAlreadyEncoded { get; set; }

        public bool IsCOANotExist { get; set; }

    }
}
