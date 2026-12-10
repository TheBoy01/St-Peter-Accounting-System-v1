using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblCancellationRemarks
    {

        public int Idx { get; set; }

        public string SourceDoc { get; set; }

        public string SourceType { get; set; }

        public string Remarks { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
