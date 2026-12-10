using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceDtl
    {
        public qryInvoiceDtl()
        {
            InvoiceDtlNo = string.Empty;
            InvoiceNo = string.Empty;
            AccountCode = string.Empty;
            AccountDesc = string.Empty;
            TerritoryCode = string.Empty;
            DivisionCode = string.Empty;
            DepartmentCode = string.Empty;

        }

        [Required]
        [StringLength(12)]
        public string InvoiceDtlNo { get; set; }

        [Required]
        [StringLength(12)]
        public string InvoiceNo { get; set; }

        [Required]
        [StringLength(10)]
        public string AccountCode { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountDesc { get; set; }

        [Required]
        [StringLength(10)]
        public string TerritoryCode { get; set; }

        [Required]
        [StringLength(10)]
        public string DivisionCode { get; set; }

        [Required]
        [StringLength(10)]
        public string DepartmentCode { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Debit { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Credit { get; set; }

        [Required]
        [StringLength(25)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [Required]
        [StringLength(25)]
        public string EditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
