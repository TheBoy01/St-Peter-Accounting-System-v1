using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblAuthorizationDtl
    {
        public int Idx { get; set; }

        public string BatchNo { get; set; }

        public string SourceDoc { get; set; }

        public string ID { get; set; }

        public string BranchCode { get; set; }

        public string TrxMonth { get; set; }

        public int? TrxWeek { get; set; }

        public string Remarks { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string DepartmentCode { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public DateTime AuditDate { get; set; }

        public string AuditUser { get; set; }

    }

}
