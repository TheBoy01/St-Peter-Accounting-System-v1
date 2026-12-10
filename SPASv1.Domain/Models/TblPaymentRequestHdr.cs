using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblPaymentRequestHdr
    {
        public TblPaymentRequestHdr()
        {
            RequestNo = string.Empty;
            RequestDate = DateTime.Now;
            RequesterName = string.Empty;
            DeptCode = string.Empty;
            RequestStatus = string.Empty;
            CheckName = string.Empty;
            VendorID = string.Empty;
            RequestType = 0;
            AmountDue = 0.00M;
            DueDate = Convert.ToDateTime("1/1/1900");
            Reference = string.Empty;
            VendorATC = string.Empty;
            Purpose = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        //[Key]
        [StringLength(12)]
        public string RequestNo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime RequestDate { get; set; }

        //[StringLength(225)]
        public string RequesterName { get; set; }

        //[StringLength(10)]
        public string DeptCode { get; set; }

        //[StringLength(5)]
        public string RequestStatus { get; set; }

        //[StringLength(225)]
        public string CheckName { get; set; }

        //[StringLength(15)]
        public string VendorID { get; set; }

        public int RequestType { get; set; }

        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [StringLength(50)]
        public string Reference { get; set; }

        [StringLength(6)]
        public string VendorATC { get; set; }

        [StringLength(150)]
        public string Purpose { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
