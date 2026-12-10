using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryGLReport
    {

        //public string JournalNo { get; set; }
        public int JournalNo { get; set; }

        public DateTime JournalDate { get; set; }

        public string SourceType { get; set; }

        public string SourceDoc { get; set; }

        public string ReferenceNo { get; set; }

        public string Remarks { get; set; }

        public string TerritoryCode { get; set; }

        public string DivisionCode { get; set; }

        public string DepartmentCode { get; set; }

        public string AccountCode { get; set; }

        public string AccountName { get; set; }

        public decimal Amount { get; set; }

        public string Vendor { get; set; }

        public string Note { get; set; }

        public string Status { get; set; }

        //public string Remove { get; set; }
    }
}
