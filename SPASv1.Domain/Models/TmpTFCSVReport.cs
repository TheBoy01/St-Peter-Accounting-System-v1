using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TmpTFCSVReport
    {
        public DateTime EndorsementDate { get; set; }

        public DateTime ProcessDate { get; set; }

        public string LPANo { get; set; }

        public string PHName { get; set; }

        public string PHAddress { get; set; }

        public decimal Amount { get; set; }

        public string PlanType { get; set; }

        public decimal PlanValue { get; set; }

        public DateTime EffectivityDate { get; set; }

        public DateTime TerminationDate { get; set; }

        public decimal Percentage { get; set; }

        public string BranchCode { get; set; }

        public string BatchNo { get; set; }

        public string ProcessedBy { get; set; }

        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string InvoiceStatus { get; set; }
    }
}
