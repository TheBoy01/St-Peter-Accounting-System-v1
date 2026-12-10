using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryUploadCMDM
    {
        public string CMDMNo { get; set; }
        public string CMDMType { get; set; }
        public DateTime TransactionDate { get; set; }
        public string ReferenceNo { get; set; }
        public string Remarks { get; set; }
        public string CustomerId { get; set; }
        public string EmpName { get; set; }
        public string BranchCode { get; set; }
        public string TerritoryCode { get; set; }
        public string RegionCode { get; set; }
        public string AdvancesType { get; set; }
        public string Settlement { get; set; }
        public decimal Amount { get; set; }
        public decimal HandlingFee { get; set; }
        public string EntryCode { get; set; }
    }
}
