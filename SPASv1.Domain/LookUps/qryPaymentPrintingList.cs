using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.LookUps
{
    public class qryPaymentPrintingList
    {
        public string BatchNo { get; set; }

        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public string Payee { get; set; }

        public string Remarks { get; set; }

        public decimal PaymentAmount { get; set; }

        public string TypeOfPayment { get; set; }

        public string PaymentStatus { get; set; }

        [DisplayName("Print")]
        public string IsPrinted { get; set; }

        public string PayeeAccountNumber { get; set; }

        public int PaymentType { get; set; }

        public string CheckName { get; set; }

        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        //[DisplayName("APV Remarks")]
        //public string InvoiceRemarks { get; set; }

        //[DisplayName("APV Date")]
        //public DateTime InvoiceDate { get; set; }

    }
}
