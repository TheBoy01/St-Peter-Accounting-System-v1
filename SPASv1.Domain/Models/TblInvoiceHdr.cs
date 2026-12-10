using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblInvoiceHdr
    {
        public TblInvoiceHdr()
        {
            InvoiceNo = string.Empty;
            InvoiceDate = Convert.ToDateTime("1/1/1900");
            InvoiceType = string.Empty;
            ReferenceNo = string.Empty;
            ClassID = 0;
            Status = string.Empty;
            VendorID = string.Empty;
            VendorATC = string.Empty;
            DeptCode = string.Empty;
            AccountNumber = string.Empty;
            PaymentType = 0;
            VendorBankAcctNo = string.Empty;
            AmountDue = 0.00M;
            Disbursement = 0.00M;
            CheckName = string.Empty;
            Remarks = string.Empty;
            Reason = string.Empty;
            Note = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        //[Required]
        [StringLength(15)]
        [DisplayName("APV No")]
        public string InvoiceNo { get; set; }

        //[Required]
        [DataType(DataType.Date)]
        [DisplayName("APV Date")]
        public DateTime InvoiceDate { get; set; }

        //[Required]
        //[StringLength(2)]
        [DisplayName("APV Type")]
        public string InvoiceType { get; set; }

        //[Required]
        //[StringLength(50)]
        public string ReferenceNo { get; set; }

        //[Required]
        public int ClassID { get; set; }

        //[Required]
        //[StringLength(6)]
        public string Status { get; set; }

        //[Required]
        //[StringLength(15)]
        public string VendorID { get; set; }

        //[StringLength(15)]
        public string VendorATC { get; set; }

        //[Required]
        //[StringLength(10)]
        public string DeptCode { get; set; }

        //[Required]
        //[StringLength(25)]
        public string AccountNumber { get; set; }

        //[Required]
        public int PaymentType { get; set; }

        //[Required]
        //[StringLength(15)]
        public string VendorBankAcctNo { get; set; }

        //[Required]
        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        //[Required]
        [DataType(DataType.Currency)]
        public decimal Disbursement { get; set; }

        //[StringLength(75)]
        public string CheckName { get; set; }

        //[Required]
        //[StringLength(200)]
        public string Remarks { get; set; }

        //[StringLength(200)]
        public string Reason { get; set; }

        public string Note { get; set; }

        //[Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        //[Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        //[Required]
        [StringLength(25)]
        public string EditUser { get; set; }

        //[Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
