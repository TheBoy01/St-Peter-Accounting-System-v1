using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceBUDtl
    {
        public string RefNo { get; set; }

        public string InvoiceDtlNo { get; set; }

        public string InvoiceNo { get; set; }

        public string AccountCode { get; set; }

        public string AccountDesc { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string DepartmentCode { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }
}
