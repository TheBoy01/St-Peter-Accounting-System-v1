using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceBU_ExcelDetails_RF
    {

        public string Reference_No { get; set; }

        public string Class_ID { get; set; }

        public string Vendor_ID { get; set; }

        public string Vendor_LN { get; set; }

        public string Vendor_FN { get; set; }

        public string Vendor_MN { get; set; }

        public string Vendor_CompanyName { get; set; }

        public string Vendor_CheckName { get; set; }

        public string Account_DeptCode { get; set; }

        public string Reason { get; set; }

        public string InvoiceDate { get; set; }

        public int PaymentType { get; set; }

        public string AccountNo { get; set; }

        public decimal DebitAmount { get; set; }

        public decimal Repairs_Maintenance { get; set; }

        public decimal Light_Water { get; set; }

        public decimal Tel_Faxes { get; set; }

        public decimal Seminar_Training { get; set; }

        public decimal Office_Supplies { get; set; }

        public decimal Transportation_Expense { get; set; }

        public decimal Misc_Expense { get; set; }

        public decimal Freight_Postage { get; set; }

        public decimal Wreath { get; set; }

        public decimal StaffBenefits_Others { get; set; }

        public decimal Taxes_Licenses { get; set; }

        public decimal Credit_AP { get; set; }
    }
}
