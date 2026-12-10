using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class SIMPParams
    {
        public string InvalidVendorID { get; set; }

        public bool IsEqualAmount { get; set; }

        public bool IsValidInvoice { get; set; }

        public bool IsAccountCodeNotExists { get; set; }

        public bool IsNoRemainingQty { get; set; }

        public bool IsCheckSeriesInsufficient { get; set; }

        public bool HasUnsentAdvise { get; set; }

    }
}
