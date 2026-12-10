using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryUploadCMDMEntry
    {
        public string CMDMNo { get; set; }
        public string ReferenceNo { get; set; }
        public string AccountCode { get; set; }
        public string TerritoryCode { get; set; }
        public string RegionCode { get; set; }
        public string BranchCode { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
