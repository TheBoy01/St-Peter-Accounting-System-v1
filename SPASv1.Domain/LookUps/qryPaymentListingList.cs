using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class qryPaymentListingList
    {
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }
        public string FullName { get; set; }
        public string VendorID { get; set; }
        public decimal AmountDue { get; set; }
        public decimal Balance { get; set; }
        public string TypeOfPayment { get; set; }
        public int ClassID { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }  

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        public string Reason { get; set; }

        [DisplayName("Bank Account Details")]
        public string BankAcct { get; set; }
      
    }
}
