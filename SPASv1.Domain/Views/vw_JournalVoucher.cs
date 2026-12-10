using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class vw_JournalVoucher
    {
        public String JVNo { get; set; }
        public DateTime JVDate { get; set; }
        public String SubClass { get; set; }
        public String Reference { get; set; }
        public String Remarks { get; set; }
        public Decimal Amount { get; set; }
        public String Author { get; set; }
        public String AuthorName { get; set; }
        public DateTime AuditDate { get; set; }
        public String Status { get; set; }
        public String Editor { get; set; }
        public String EditorName { get; set; }
        public DateTime EditDate { get; set; }
    }
}
