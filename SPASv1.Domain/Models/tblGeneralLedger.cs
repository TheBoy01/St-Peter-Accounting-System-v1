using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblGeneralLedger
    {
        public int JournalNo { get; set; }

        public DateTime JournalDate { get; set; }

        public DateTime AccountingDate { get; set; }

        public string SourceType { get; set; }

        public string SourceDoc { get; set; }

        public string ReferenceNo { get; set; }

        public string Remarks { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string DepartmentCode { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public string Note { get; set; }

        public bool IsVoid { get; set; }

        public DateTime AuditDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime EditDate { get; set; }

        public string EditUser { get; set; }

    }

}
