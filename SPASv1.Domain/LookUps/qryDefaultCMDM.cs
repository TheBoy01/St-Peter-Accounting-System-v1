using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryDefaultCMDM
    {
        public string AccCode { get; set; }
        public string AccDesc { get; set; }
        public string BranchAcc { get; set; }
        public string RegionAcc { get; set; }
        public string TerritoryAcc { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public int Sort { get; set; }
    }
}
