using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPaymentInquiry
    {
        [DisplayName("Batch No.")]
        public string BatchNo { get; set; }

        [DisplayName("Payment No.")]
        public string PaymentNumber { get; set; }

        [DisplayName("APV No.")]
        public string APVNo { get; set; }

        [DisplayName("Payment Date")]
        public DateTime PaymentDate { get; set; }

        [DisplayName("Payment Amount")]
        public decimal PaymentAmount { get; set; }

        [DisplayName("Payee Name")]
        public string PayeeName { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        [DisplayName("Payment Type")]
        public string PaymentType { get; set; }

        [DisplayName("Payment Status")]
        public string PaymentStatus { get; set; }

        [DisplayName("Check No")]
        public string CheckNo { get; set; }
         
        [DisplayName("Remarks")]
        public string Remarks { get; set; }

        [DisplayName("Created Payment by")]
        public string PaymentAuditUser { get; set; }

        [DisplayName("Created APV by")]
        public string APVAuditUser { get; set; }

        [DisplayName("Bank Status")]
        public string BankStatus { get; set; }

    }
}
