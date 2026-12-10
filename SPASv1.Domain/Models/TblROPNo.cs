using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblROPNo
    {
        public string ROPReferenceNo { get; set; }

        public string ROPNo { get; set; }

        public string Schedule { get; set; }

        public DateTime ReleaseDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
