using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class refLifeplanDirectory
    {

        public string TerritoryCode { get; set; }

        public string RegionCode { get; set; }

        public string TerritoryHead { get; set; }

        public string RMName { get; set; }

        public string Branchcode { get; set; }

        public string BMName { get; set; }

        public string TH_Cp1andCp2 { get; set; }

        public string RM_Cp1andCp2 { get; set; }

        public string BM_Cp1andCp2 { get; set; }

        public string AuditUser { get; set; }

        public DateTime? AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime? EditDate { get; set; }

        public string Email { get; set; }

        public string BranchAddress { get; set; }

        public string TelephoneNo { get; set; }


    }
}
