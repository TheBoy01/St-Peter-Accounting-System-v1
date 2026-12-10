using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPaymentDetails
    {

        public string Account { get; set; }

        public string AccountDesc { get; set; }

        public string Territory { get; set; }

        public string Division { get; set; }

        public string Department { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

    }
}
