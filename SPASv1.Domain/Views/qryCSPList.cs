using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryCSPList
    {
        [DisplayName("Uploaded Bill Date")]
        public DateTime BillingDate { get; set; }

        public string BillingNo { get; set; }

        public string VendorID { get; set; }

        public string Purpose { get; set; }

        public decimal DisbursementAmount { get; set; }

        public decimal AmountDue { get; set; }

        public string Remarks { get; set;  }

    }
}
