using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryISIMP_Grid_Info
    {

        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public string CheckName { get; set; }

        public string VendorID { get; set; }

    }
}
