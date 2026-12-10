using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPopPaymentInfoDtl
    {

        public string AccountCode { get; set; }

        public string AccountDesc { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string Department { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

    }
}
