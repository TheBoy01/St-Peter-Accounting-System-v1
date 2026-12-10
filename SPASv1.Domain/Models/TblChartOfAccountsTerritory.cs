using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblChartOfAccountsTerritory
    {
        public string AccountCode { get; set; }

        public string TerritoryCode { get; set; }

        public string TerritoryDesc { get; set; }

        public string TerritoryHead { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }

}
