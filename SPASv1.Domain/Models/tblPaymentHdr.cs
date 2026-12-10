using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class tblPaymentHdr
    {

        public string BatchNo { get; set; }

        public string PaymentNumber { get; set; }

        public DateTime PaymentDate { get; set; }

        public decimal PaymentAmount { get; set; }

        public string PaymentStatus { get; set; }

        public int PaymentType { get; set; }

        public string VendorID { get; set; }

        public string CheckNo { get; set; }

        public string CheckName { get; set; }

        public string InvoiceNo { get; set; }

        public string Remarks { get; set; }

        public string AccountNo { get; set; }

        public bool IsPrinted { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }



    }
}
