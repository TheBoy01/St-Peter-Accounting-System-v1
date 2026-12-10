using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryBatchLoaderContents
    {
        public string BatchName { get; set; }

        public string Index { get; set; }

        public string Reference_No { get; set; }

        public string Class_ID { get; set; }

        public string VendorName { get; set; }
        //5
        public string Vendor_ID { get; set; }

        public string Vendor_LN { get; set; }

        public string Vendor_FN { get; set; }

        public string Vendor_MN { get; set; }

        public string Vendor_CompanyName { get; set; }
        //10
        public string Vendor_CheckName { get; set; }

        public string Vendor_ATC { get; set; }

        public string Vendor_BankAccountNo { get; set; }

        public string Account_DeptCode { get; set; }
        //14
        public decimal Amount { get; set; }

        public decimal DEBIT_AMOUNT { get; set; }

        public decimal DEBIT_INPUT { get; set; }

        public decimal CREDIT_WTAX { get; set; }

        public decimal CREDIT_MISC { get; set; }

        public decimal CREDIT_AP { get; set; }

        public string Remarks { get; set; }
        //20
        public string Purpose { get; set; }

        public string Reason { get; set; }

        public int PaymentType { get; set; }

        public string AccountNo { get; set; }

        public string InvoiceDate { get; set; }

        [DisplayName("Endorsement Date")]
        public DateTime EndorsedDate { get; set; }

         [DisplayName("Remarks")]
        public string Error { get; set; }

    }
}
