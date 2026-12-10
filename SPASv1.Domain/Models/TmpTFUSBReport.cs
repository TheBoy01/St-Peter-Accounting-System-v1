using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TmpTFUSBReport
    {
        public string BatchNo { get; set; }
        public DateTime ProcessDate { get; set; }
        public decimal Amount { get; set; }
        public decimal Discount { get; set; }
        public decimal AP { get; set; }
        public string ClassID { get; set; }
        public string BranchCode { get; set; }
        public string LPANo { get; set; }
        public decimal PlanBalance { get; set; }
        public string PlanType { get; set; }
        public decimal PlanValue { get; set; }
        public DateTime DateOfDeath { get; set; }
        public string PHName { get; set; }
        public string Beneficiary { get; set; }
    }
}
