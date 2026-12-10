using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryAssignCheck
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string Branch { get; set; }
        public string LastUsedChequeNo { get; set; }
        public string PaymentType { get; set; }
    }
}
