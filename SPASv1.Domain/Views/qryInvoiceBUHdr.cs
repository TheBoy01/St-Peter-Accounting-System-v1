using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceBUHdr
    { 
        public qryInvoiceBUHdr()
        {
            InvoiceNo = string.Empty;
            InvoiceDate = Convert.ToDateTime("1/1/1900");
            InvoiceType = string.Empty;
            ReferenceNo = string.Empty;
            ClassID = 0;
            ClassIDDesc = string.Empty;
            Status = string.Empty;
            VendorID = string.Empty;
            VendorName = string.Empty;
            VendorATC = string.Empty;
            DeptCode = string.Empty;
            AccountNumber = string.Empty;
            PaymentType = 0;
            VendorBankAcctNo = string.Empty;
            AmountDue = 0.00M;
            Disbursement = 0.00M;
            AccountsDeptCode = string.Empty;
            CheckName = string.Empty;
            Reason = string.Empty;
            Purpose = string.Empty;
            Remarks = string.Empty;
            //AuditUser = string.Empty;
            //AuditDate = DateTime.Now;
            //EditUser = string.Empty;
            //EditDate = DateTime.Now;
        }

        //[Required]
        //[StringLength(12)]
        public string InvoiceNo { get; set; }

        //[Required]
        //[DataType(DataType.Date)]
        public DateTime InvoiceDate { get; set; }

        //[Required]
        //[StringLength(2)]
        public string InvoiceType { get; set; }

        //[DisplayName("Reference No.")]
        //[Required]
        [StringLength(20)]
        public string ReferenceNo { get; set; }
        
        //[Required]
        public int ClassID { get; set; }

         [DisplayName("Class ID")]
        public string ClassIDDesc { get; set; }

        //[Required]
        //[StringLength(6)]
        public string Status { get; set; }

        //[Required]
        //[StringLength(15)]
        public string VendorID { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }
        
        [StringLength(6)]
        public string VendorATC { get; set; }

        [DisplayName("Department Code")]
        //[Required]
        [StringLength(10)]
        public string DeptCode { get; set; }

        //[Required]
        [StringLength(25)]
        public string AccountNumber { get; set; }

        //[Required]
        public int PaymentType { get; set; }

        //[Required]
        [StringLength(15)]
        public string VendorBankAcctNo { get; set; }

        [Required]
        [StringLength(10)]
        public string AccountsDeptCode { get; set; }

        [DisplayName("Amount Due")]
        //[Required]
        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        
        //[Required]
        [DataType(DataType.Currency)]
        public decimal Disbursement { get; set; }

        [StringLength(75)]
        public string CheckName { get; set; }

        [DisplayName("APV Reason")]
        //[Required]
        [StringLength(200)]
        public string Reason { get; set; }

         [DisplayName("APV Purpose")]
        public string Purpose { get; set; }

        //[Required]
        [StringLength(25)]
        public string Remarks { get; set; }

        ////[Required]
        //[DataType(DataType.DateTime)]
        //public DateTime AuditDate { get; set; }

        ////[Required]
        //[StringLength(25)]
        //public string EditUser { get; set; }

        ////[Required]
        //[DataType(DataType.DateTime)]
        //public DateTime EditDate { get; set; }

    }
}
