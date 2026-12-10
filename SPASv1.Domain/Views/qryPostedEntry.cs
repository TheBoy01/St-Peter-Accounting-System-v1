using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPostedEntry
    {
        [DisplayName("Reference")]
        public String Reference { get; set; }

        [DisplayName("Transaction Date")]
        public DateTime TransactionDate { get; set; }

        [DisplayName("COA Code")]
        public String AccountCode { get; set; }

        [DisplayName("Description")]
        public String AccountDesc { get; set; }

        [DisplayName("Territory Code")]
        public String TerritoryCode { get; set; }

        [DisplayName("Region Code")]
        public String RegionCode { get; set; }

        [DisplayName("Branch Code")]
        public String BranchCode { get; set; }

        [DisplayName("Debit")]
        public Decimal Debit { get; set; }

        [DisplayName("Credit")]
        public Decimal Credit { get; set; }
    }
}
