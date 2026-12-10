using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryWithHoldingTax
    {
        public string Name { get; set; }

        public string ATC { get; set; }

        public decimal BaseAmount { get; set; }

        public decimal Tax { get; set; }

    }
}
