using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPNBInstapay
    {

        public string SourceAccount { get; set; }

        public decimal Amount { get; set; }

        public string PayeeAccount { get; set; }

        public string BankCode { get; set; }

        public string PayeeName { get; set; }

        public string PayeeAddress { get; set; }

        public string PayeeEmailAddress { get; set; }

        public string Purpose { get; set; }

    }
}
