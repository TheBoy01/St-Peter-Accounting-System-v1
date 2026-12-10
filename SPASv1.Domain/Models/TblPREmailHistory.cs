using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblPREmailHistory
    {

        public int Idx { get; set; }

        public string Status { get; set; }

        public string ErrorMsg { get; set; }

        public string Subject { get; set; }

        public string RequestNo { get; set; }

        public string AuthorizedBy { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
