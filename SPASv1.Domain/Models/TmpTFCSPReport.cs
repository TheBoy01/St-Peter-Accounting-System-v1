using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TmpTFCSPReport
    {
        public DateTime EndorsementDate { get; set; }

        public DateTime ProcessDate { get; set; }

        public string LPANo { get; set; }

        public string PHName { get; set; }

        public string PHAddress { get; set; }
        
        public decimal CSPAmount { get; set; }
        
        public string DeceasedName { get; set; }

        public DateTime DateOfDeath { get; set; }

        public string Mortuary { get; set; }

        public string PlanType { get; set; }

        public decimal PlanValue { get; set; }

        public DateTime TerminationDate { get; set; }

        public string BranchCode { get; set; }

        public string BillingNo { get; set; }
        
        public string ProcessedBy { get; set; }
        
        public string InvoiceNo { get; set; }

        public DateTime InvoiceDate { get; set; }

        public string InvoiceStatus { get; set; }
    }
}
