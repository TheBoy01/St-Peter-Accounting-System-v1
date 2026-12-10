using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryAdvisePaymentList
    {

        public string BatchNo { get; set; }

        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public string PaymentType { get; set; }

        public string VendorName { get; set; }

        public string CheckNo { get; set; }

        public string DeptCode { get; set; }

        public string Email { get; set; }

        public string ContactNo { get; set; }

        public string Territory { get; set; }

    }
}
