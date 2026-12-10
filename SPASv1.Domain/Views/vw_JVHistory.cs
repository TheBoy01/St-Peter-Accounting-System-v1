using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class vw_JVHistory
    {
        public string JVNo { get; set; }
        public DateTime JVDate { get; set; }
        public string SubClass { get; set; }
        public string Reference { get; set; }
        public string Remarks { get; set; }
        public decimal Amount { get; set; }
        public string Author { get; set; }
        public string AuthorName { get; set; }
        public string HistoryID { get; set; }
        public string Status { get; set; }
        public int Sort { get; set; }
        public DateTime AuditDate { get; set; }
        public string Editor { get; set; }
        public string EditorName { get; set; }
    }
}
