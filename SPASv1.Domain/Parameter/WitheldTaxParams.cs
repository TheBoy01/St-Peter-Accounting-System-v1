using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Parameter
{
    public class WitheldTaxParams
    {

        public List<string> IsPrintedForm2307List { get; set; }
        public string IsAuthorized { get; set;  }
        public List<string> SelectedInvoiceList { get; set; }

    }
}
