using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPRBatchUpload
    {

        public string RequesterName { get; set; }

        public string DeptCode { get; set; }

        public string DtlDeptCode { get; set; }

        [DisplayName("Vendor ID")]
        public string VendorID { get; set; }

        [DisplayName("Company Name")]
        public string CompanyName { get; set; }

         [DisplayName("Checkname")]
        public string CheckName { get; set; }

         [DisplayName("Class ID")]
        public string ClassID { get; set; }

         [DisplayName("Amount")]
        public decimal AmountDue { get; set; }

         [DisplayName("Due Date")]
        public DateTime DueDate { get; set; }

         [DisplayName("Reference No")]
        public string ReferenceNo { get; set; }

        public string Purpose { get; set; }

         [DisplayName("Reason")]
        public string Reason { get; set; }

         [DisplayName("Vendor ATC")]
         public string VendorATC { get; set; }

         //public string ScannedDocs { get; set; }

        [DisplayName("Remarks")]
         public string Error { get; set; }


    }
}
