using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblBatchUploadInvoiceHdr
    {
        public TblBatchUploadInvoiceHdr()
        {
            BatchNo = string.Empty;
            InvoiceNo = string.Empty;
            InvoiceDate = DateTime.Now;
            AmountDue = 0.00M;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
        }
        [DisplayName("Batch No")]
        [StringLength(12)]
        public string BatchNo { get; set; }

        [StringLength(15)]
        public string InvoiceNo { get; set; } 

        [StringLength(20)]
        public string ReferenceNo { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime InvoiceDate { get; set; }

        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

    }
}
