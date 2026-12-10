using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPaymentCancellation
    {
         [DisplayName("Payment No")]
        public string PaymentNumber { get; set; }

        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

         [DisplayName("Payment Date")]
        public DateTime PaymentDate { get; set; }

        public string Remarks { get; set; }

         [DisplayName("Check Name")]
        public string CheckName { get; set; }

         [DisplayName("Vendor Name")]
        public string PayeeName { get; set; }

         [DisplayName("Amount")]
        public decimal PaymentAmount { get; set; }

        [DisplayName("Is Printed")]
        public string IsPrinted { get; set; }

        [DisplayName("Status")]
        public string PaymentStatus { get; set; }

        [DisplayName("Check No")]
        public string CheckNo { get; set; }

    }
}
