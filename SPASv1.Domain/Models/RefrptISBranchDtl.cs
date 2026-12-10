using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefRptISBranchDtl
    {
        public int SortNo { get; set; }

        public string PrimaryHeader { get; set; }

        public string AccountCode { get; set; }

        public decimal PercentageDeduction { get; set; }

        public string Formula { get; set; }

    }
}
