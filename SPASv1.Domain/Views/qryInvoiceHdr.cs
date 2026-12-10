using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceHdr
    {

        public qryInvoiceHdr()
        {
            InvoiceNo = string.Empty;
            InvoiceDate = DateTime.Now;
            InvoiceType = string.Empty;
            RefNo = string.Empty;
            ClassID = 0;
            Status = string.Empty;
            VendorID = string.Empty;
            DeptCode = string.Empty;
            PaymentType = string.Empty;
            VendorBankAcctNo = string.Empty;
            AmountDue = 0.00M;
            Disbursement = 0.00M;
            Checkname = string.Empty;
            Remarks = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;

        }

        //[Required]
        //[StringLength(12)]
        public string InvoiceNo { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime InvoiceDate { get; set; }

        [Required]
        [StringLength(2)]
        public string InvoiceType { get; set; }

        [Required]
        [StringLength(20)]
        public string RefNo { get; set; }
         
        [Required]
        public int ClassID { get; set; }

        [Required]
        [StringLength(6)]
        public string Status { get; set; }

        [Required]
        [StringLength(15)]
        public string VendorID { get; set; }

        [Required]
        [StringLength(10)]
        public string DeptCode { get; set; }

        [Required]
        [StringLength(10)]
        public string PaymentType { get; set; }

        [Required]
        [StringLength(15)]
        public string VendorBankAcctNo { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Disbursement { get; set; }

        [Required]
        [StringLength(150)]
        public string Checkname { get; set; }

        [Required]
        [StringLength(200)]
        public string Remarks { get; set; }

        [Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [Required]
        [StringLength(25)]
        public string EditUser {get; set;}

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

      
    }
}
