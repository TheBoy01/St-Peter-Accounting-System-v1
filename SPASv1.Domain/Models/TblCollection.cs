using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblCollection
    {
        public int Idx { get; set; }

        public string ID { get; set; }

        public string PHID { get; set; }

        public string BranchCode { get; set; }

        public string PHCode { get; set; }

        public string TrxMonth { get; set; }

        public int TrxWeek { get; set; }

        public string TrxType { get; set; }

        public DateTime TrxDate { get; set; }

        public string Remarks { get; set; }

        public string AccountCode { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string DeptCode { get; set; }

        public decimal? Debit { get; set; }

        public decimal? Credit { get; set; }

        public string AccountName { get; set; }

        public int SORT { get; set; }

        public string UserView { get; set; }

    }

}
